using FrostySdk.Managers.Entries;
using LevelEditorPlugin.Library;
using Frosty.Controls;
using Frosty.Core;
using Frosty.Core.Viewport;
using FrostySdk;
using FrostySdk.Ebx;
using FrostySdk.IO;
using FrostySdk.Managers;
using FrostySdk.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MeshSet = LevelEditorPlugin.Resources.MeshSet;
using BundleType = FrostySdk.Managers.Entries.BundleType;

namespace LevelEditorPlugin.Managers
{
    public class BundleManager
    {
        #region -- Singleton --

        public static BundleManager Instance { get; private set; } = new BundleManager();
        private BundleManager() { }

        #endregion

        private EbxAssetEntry meshVarDb;
        private MeshVariationMaterial materialRef;

        private HashSet<EbxAssetEntry> visited = new HashSet<EbxAssetEntry>();
        private HashSet<EbxAssetEntry> resManaged = new HashSet<EbxAssetEntry>();

        public void Manage(List<int> bundles, EbxAssetEntry rootEntry, MeshVariationMaterial material = null, bool clear = true)
        {
            foreach (int bundle in bundles)
            {
                if (rootEntry.IsInBundle(bundle))
                    return;
            }

            FindMeshVarDb(bundles);

            materialRef = material;
            Manage(bundles, rootEntry);

            if (clear)
            {
                Clear();
            }
        }

        public void Clear()
        {
            meshVarDb = null;
            visited.Clear();
            resManaged.Clear();
        }

        private void Manage(List<int> bundles, EbxAssetEntry rootEntry)
        {
            if (!visited.Add(rootEntry))
                return;

            if (!HasSubLevelBundles(rootEntry))
                return;

            foreach (var bundle in bundles)
            {
                if (rootEntry.IsInBundle(bundle))
                    continue;

                rootEntry.AddedBundles.Add(bundle);
            }

            ManageRes(bundles, rootEntry);
            foreach (var guid in rootEntry.EnumerateDependencies())
            {
                var entry = App.AssetManager.GetEbxEntry(guid);
                bool contains = visited.Contains(entry);

                Manage(bundles, entry);

                if (!contains)
                {
                    ManageRes(bundles, entry);
                }
            }
        }

        private void ManageRes(List<int> bundles, EbxAssetEntry entry)
        {
            if (!resManaged.Add(entry))
                return;

            var asset = App.AssetManager.GetEbx(entry);
            object rootObject = asset.RootObject;

            if (EbxHelper.Is(rootObject, "MeshAsset") && EbxHelper.As(rootObject, "MeshAsset") is var mesh)
            {
                var res = App.AssetManager.GetResEntry(mesh.MeshSetResource);
                var occluderRes = App.AssetManager.GetResEntry(mesh.OccluderMeshResource);

                ManageRes(bundles, res, entry);
                ManageRes(bundles, occluderRes, entry);

                var meshSet = App.AssetManager.GetResAs<MeshSet>(res);
                foreach (var lod in meshSet.Lods)
                {
                    var chunkEntry = App.AssetManager.GetChunkEntry(lod.ChunkId);

                    ManageChunk(bundles, chunkEntry, res);
                }

                var dbEntry = MeshVariationDb.GetVariations(entry.Guid);

                MeshVariation mv = null;
                if (dbEntry != null)
                {
                    mv = dbEntry.GetVariation(MeshVariationDbEntry.ROOT_VARIATION);
                }

                var materials = new List<dynamic>();

                foreach (var matRef in mesh.Materials)
                {
                    var mat = EbxHelper.As(matRef.Internal, "MeshMaterial");
                    if (materialRef == null)
                    {
                        if (mv == null)
                            break;

                        int idx = mv.Materials.FindIndex(a => a.MaterialGuid == mat.GetInstanceGuid().ExportedGuid);
                        if (idx == -1)
                            continue;

                        ProcessMaterial(mv.Materials[idx], mat);
                    }
                    else
                    {
                        ProcessMaterial(materialRef, mat);
                    }
                }

                void ProcessMaterial(MeshVariationMaterial material, dynamic mat)
                {
                    dynamic texParams = material.TextureParameters;
                    var matTexParams = new List<dynamic>();

                    foreach (var texParam in texParams)
                    {
                        var texEntry = App.AssetManager.GetEbxEntry(texParam.Value.External.FileGuid);
                        Manage(bundles, texEntry);
                        ManageRes(bundles, texEntry);

                        matTexParams.Add(EbxHelper.Create("TextureShaderParameter", o0 =>
                        {
                            o0.ParameterName = texParam.ParameterName;
                            o0.Value = texParam.Value;
                        }));
                    }

                    dynamic newMaterial = EbxHelper.Create("MeshVariationDatabaseMaterial");
                    newMaterial.Material = new PointerRef(new EbxImportReference
                    {
                        FileGuid = entry.Guid,
                        ClassGuid = mat.GetInstanceGuid().ExportedGuid
                    });
                    foreach (dynamic texParam in matTexParams)
                    {
                        newMaterial.TextureParameters.Add(texParam);
                    }
                    materials.Add(newMaterial);
                }

                if (meshVarDb != null)
                {
                    var dbAsset = App.AssetManager.GetEbx(meshVarDb);
                    var db = EbxHelper.As(dbAsset.RootObject, "MeshVariationDatabase");
                    bool hasEntry = EbxHelper.Items((object)db.Entries).Any(e => 
                        e.Mesh.External.FileGuid == entry.Guid && 
                        e.Mesh.External.ClassGuid == mesh.__InstanceGuid.ExportedGuid);

                    if (!hasEntry)
                    {
                        dynamic newEntry = EbxHelper.Create("MeshVariationDatabaseEntry");
                        newEntry.Mesh = new PointerRef(new EbxImportReference
                        {
                            FileGuid = entry.Guid,
                            ClassGuid = mesh.__InstanceGuid.ExportedGuid
                        });
                        foreach (dynamic newMat in materials)
                        {
                            newEntry.Materials.Add(newMat);
                        }
                        db.Entries.Add(newEntry);

                        dbAsset.AddDependency(entry.Guid);
                        foreach (var texParam in materials.SelectMany(m => EbxHelper.Items((object)m.TextureParameters)))
                        {
                            dbAsset.AddDependency(texParam.Value.External.FileGuid);
                        }

                        App.AssetManager.ModifyEbx(meshVarDb.Name, dbAsset);
                    }
                }
            }
            else if (EbxHelper.Is(rootObject, "TextureAsset") && EbxHelper.As(rootObject, "TextureAsset") is var texture)
            {
                var res = App.AssetManager.GetResEntry(texture.Resource);
                ManageRes(bundles, res, entry);

                var textureRes = App.AssetManager.GetResAs<Texture>(res);
                var chunkEntry = App.AssetManager.GetChunkEntry(textureRes.ChunkId);
                ManageChunk(bundles, chunkEntry, res);
            }
            else if (EbxHelper.Is(rootObject, "HavokAsset") && EbxHelper.As(rootObject, "HavokAsset") is var physics)
            {
                var res = App.AssetManager.GetResEntry(physics.Resource);
                ManageRes(bundles, res, entry);
            }

            // technically there should be a lot more resources to be managed
            // but we're only using this for the level editor to add objects
        }

        private void ManageRes(List<int> bundles, ResAssetEntry resEntry, AssetEntry linked)
        {
            if (resEntry == null)
                return;

            if (!HasSubLevelBundles(resEntry))
                return;

            linked.LinkAsset(resEntry);

            foreach (var bundle in bundles)
            {
                if (resEntry.IsInBundle(bundle))
                    continue;

                resEntry.AddedBundles.Add(bundle);
            }
        }

        private void ManageChunk(List<int> bundles, ChunkAssetEntry chunkEntry, AssetEntry linked)
        {
            if (chunkEntry == null)
                return;

            if (!HasSubLevelBundles(chunkEntry))
                return;

            linked.LinkAsset(chunkEntry);

            foreach (var bundle in bundles)
            {
                if (chunkEntry.IsInBundle(bundle))
                    continue;

                chunkEntry.AddedBundles.Add(bundle);
            }
        }

        private void FindMeshVarDb(List<int> bundles)
        {
            if (meshVarDb != null)
                return;

            foreach (var bundle in bundles)
            {
                foreach (var entry in App.AssetManager.EnumerateEbx("MeshVariationDatabase"))
                {
                    if (!entry.IsInBundle(bundle))
                        continue;

                    meshVarDb = entry;
                    return;
                }
            }
        }

        private bool HasSubLevelBundles(AssetEntry entry)
        {
            return entry.Bundles.Any(b => App.AssetManager.GetBundleEntry(b).Type == BundleType.SubLevel)
                || (entry.Bundles.Count == 0 && entry.IsAdded); // if it's newly created
        }
    }
}
