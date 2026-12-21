using FrostySdk.Managers.Entries;
using LevelEditorPlugin.Library;
using Frosty.Core;
using Frosty.Core.Controls;
using Frosty.Core.Viewport;
using Frosty.Core.Windows;
using FrostySdk;
using FrostySdk.Attributes;
using FrostySdk.Ebx;
using FrostySdk.IO;
using FrostySdk.Managers;
using FrostySdk.Resources;
using LevelEditorPlugin.Data;
using LevelEditorPlugin.Entities;
using LevelEditorPlugin.Layers;
using LevelEditorPlugin.Render;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml;
using TexturePlugin;

namespace LevelEditorPlugin.Editors.Exporters
{
    public class LevelExporter
    {
        private class LevelExportSettings
        {
            [DisplayName("Mesh LOD")]
            public int LODIndex { get; set; } = 0;

            [DisplayName("Export Prefabs")]
            public bool ExportPrefabs { get; set; } = true;

            [DisplayName("Use Alpha In Materials")]
            public bool UseAlpha { get; set; } = true;

            [DisplayName("Use Emission In Materials")]
            public bool UseEmission { get; set; } = false;
            [DisplayName("Terrain Decimation (none = 1)")]
            public float TerrainDecimation { get; set; } = 0.05f;
        }

        private SceneLayer rootLayer;
        private LevelExportSettings exportSettings;
        private TextureExporter textureExporter = new TextureExporter();

        private Dictionary<string, bool> hasExportedMesh = new Dictionary<string, bool>();
        private XmlWriter xmlWriterMeshes;
        private XmlWriter xmlWriterMaterials;

        private uint smiCount = 0; //Static Model Instances
        private uint objCount = 0; //ObjectRefs
        private uint spatialCount = 0; //SpatialObjRefs

        public LevelExporter(SceneLayer root)
        {
            rootLayer = root;

            exportSettings = new LevelExportSettings
            {
                LODIndex = Config.Get("LODIndex", 0),
                ExportPrefabs = Config.Get("ExportPrefabs", true),
                UseAlpha = Config.Get("UseAlpha", true),
                UseEmission = Config.Get("UseEmission", false),
                TerrainDecimation = Config.Get("TerrainDecimation", 0.05f)
            };

            if (FrostyImportExportBox.Show("Level Export Settings", FrostyImportExportType.Export, exportSettings) == MessageBoxResult.OK)
            {
                ExportLevel();

                Config.Add("LODIndex", exportSettings.LODIndex);
                Config.Add("ExportPrefabs", exportSettings.ExportPrefabs);
                Config.Add("UseAlpha", exportSettings.UseAlpha);
                if (!GameProfile.IsGW1)
                {
                    Config.Add("UseEmission", exportSettings.UseEmission);
                }
                Config.Add("TerrainDecimation", exportSettings.TerrainDecimation);

                Config.Save();
            }
        }

        private void ExportLevel()
        {
            List<SceneLayer> layers = new List<SceneLayer>();
            rootLayer.CollectLayers(layers);

            List<Entities.Entity> entityList = new List<Entities.Entity>();
            rootLayer.CollectEntities(entityList);

            //App.Logger.Log("Exporting {0} static model instances", entities.Count());
            string rootLayerName = rootLayer.LayerName;
            FileInfo fi = new FileInfo(Assembly.GetExecutingAssembly().FullName);

            string basePath = Path.Combine(Environment.CurrentDirectory, "Levels", rootLayerName);

            string meshPath = Path.Combine(basePath, "Meshes");
            string terrainPath = Path.Combine(basePath, "TerrainChunks");
            string texturePath = Path.Combine(basePath, "Textures");
            string lightingPath = Path.Combine(basePath, "Lights");

            Directory.CreateDirectory(basePath);
            Directory.CreateDirectory(meshPath);
            Directory.CreateDirectory(terrainPath);
            Directory.CreateDirectory(texturePath);
            Directory.CreateDirectory(lightingPath);

            Stopwatch timer = new Stopwatch();
            timer.Start();

            FrostyTaskWindow.Show("Exporting " + rootLayerName, "", (task) =>
            {
                uint totalCount = (uint)layers.Count();

                XmlWriterSettings settings = new XmlWriterSettings
                {
                    Indent = true,
                    OmitXmlDeclaration = true,
                };
                xmlWriterMeshes = XmlWriter.Create(Path.Combine(meshPath, rootLayerName) + ".xml", settings);
                xmlWriterMaterials = XmlWriter.Create(Path.Combine(basePath, "Materials.xml"), settings);

                xmlWriterMeshes.WriteStartElement("FrostbiteLevel");
                xmlWriterMeshes.WriteElementString("Name", rootLayerName);
                xmlWriterMeshes.WriteElementString("Game", ProfilesLibrary.ProfileName);

                xmlWriterMeshes.WriteStartElement("Settings");

                xmlWriterMeshes.WriteElementString("LODIndex", exportSettings.LODIndex.ToString());
                xmlWriterMeshes.WriteElementString("ExportPrefabs", exportSettings.ExportPrefabs.ToString());
                xmlWriterMeshes.WriteElementString("UseAlpha", exportSettings.UseAlpha.ToString());
                if (!GameProfile.IsGW1)
                {
                    xmlWriterMeshes.WriteElementString("UseEmission", exportSettings.UseEmission.ToString());
                }
                xmlWriterMeshes.WriteElementString("TerrainDecimation", exportSettings.TerrainDecimation.ToString());

                xmlWriterMeshes.WriteEndElement();

                xmlWriterMaterials.WriteStartElement("Materials");

                FBXExporter exporter = new FBXExporter(task);

                foreach (SceneLayer item in layers)
                {
                    if (!(item.LayerName == "static_instances"))
                    {
                        xmlWriterMeshes.WriteStartElement("WorldLayer");
                        xmlWriterMeshes.WriteElementString("Name", item.LayerName);

                        List<Entities.Entity> entities = new List<Entities.Entity>();
                        item.CollectEntities(entities);

                        ExportObjects(entities.Cast<object>().ToList(), task, exporter);

                        xmlWriterMeshes.WriteEndElement();
                    }
                }

                // export any objects in the entity list for spatial prefabs or object blueprint assets
                ExportObjects(entityList.Cast<object>().ToList(), task, exporter);

                xmlWriterMeshes.WriteEndElement();
                xmlWriterMaterials.WriteEndElement();

                xmlWriterMeshes.Dispose();
                xmlWriterMaterials.Dispose();

                foreach (Entities.Entity entity in entityList)
                {
                    if (EbxHelper.Is(entity.GetRawData(), GameProfile.IsGW1 ? "PointLightEntityData" : "PbrSphereLightEntityData") && entity is Entities.Entity light)
                    {
                        EbxAssetEntry entry = App.AssetManager.GetEbxEntry(light.Owner.FileGuid);

                        task.Update($"Exporting Lights ({entry.DisplayName})");

                        AssetDefinition assetDefinition = App.PluginManager.GetAssetDefinition(entry.Type) ?? new AssetDefinition();

                        string path = Path.Combine(lightingPath, entry.DisplayName);

                        if (!File.Exists(path + ".xml"))
                        {
                            assetDefinition.Export(entry, path + ".xml", "xml");
                        }
                    }

                    if (entity is TerrainEntity)
                    {
                        TerrainEntity terrainEntity = entity as TerrainEntity;

                        int index = 0;

                        foreach (TerrainChunkRenderable terrainChunk in terrainEntity.Terrain.TerrainData.TerrainChunks)
                        {
                            task.Update($"Exporting Terrain ({terrainChunk.Level}_{index})");

                            terrainChunk.ExportToOBJ(Path.Combine(terrainPath, $"chunk_{terrainChunk.Level}_{index}.obj"));
                            index++;
                        }
                    }
                }

                timer.Stop();

                App.Logger.Log("Exported {0} static models, {1} objects, {2} spatialprefabs in {3}", smiCount, objCount, spatialCount, timer.Elapsed);
            });
        }

        private void ExportObjects(List<object> objects, FrostyTaskWindow task, FBXExporter exporter, dynamic offset = null)
        {
            string basePath = Path.Combine(Environment.CurrentDirectory, "Levels", rootLayer.LayerName);

            string meshPath = Path.Combine(basePath, "Meshes");
            string texturePath = Path.Combine(basePath, "Textures");
            string lightingPath = Path.Combine(basePath, "Lights");

            xmlWriterMeshes.WriteStartElement("StaticModelInstances");

            int count = 0;
            foreach (object entity in objects.Where(e => e is StaticModelGroupElementEntity || PluginDataTypes.IsStaticModelGroupElementEntityData(e)))
            {
                xmlWriterMeshes.WriteStartElement("StaticModelGroupElementEntity");

                dynamic smiData = (entity is StaticModelGroupElementEntity smge) ? smge.Data : entity;

                //Get required assets (Object blueprint, mesh asset)
                EbxAssetEntry objBlueprint = App.AssetManager.GetEbxEntry(smiData.Blueprint.External.FileGuid);

                if (objBlueprint == null)
                    continue;

                EbxAsset objAsset = App.AssetManager.GetEbx(objBlueprint);

                dynamic objRootAsset = objAsset.RootObject;

                EbxAssetEntry objMeshAsset = App.AssetManager.GetEbxEntry(objRootAsset.Object.Internal.Mesh.External.FileGuid);

                string path = Path.Combine(meshPath, objBlueprint.DisplayName + "_mesh.fbx");

                EbxAsset meshAssetEbx = App.AssetManager.GetEbx(objMeshAsset);
                dynamic meshAsset = meshAssetEbx.RootObject;

                if (!hasExportedMesh.TryGetValue(path, out var _))
                {
                    if (objMeshAsset == null)
                        continue;

                    //Update task

                    task.Update("StaticModel " + objMeshAsset.DisplayName);

                    //App.Logger.Log("{0}: {1}", objMeshAsset.DisplayName, smiTransform.ToString());

                    ResAssetEntry res = App.AssetManager.GetResEntry(meshAsset.MeshSetResource);
                    var meshSet = App.AssetManager.GetResAs<Resources.MeshSet>(res);

                    exporter.ExportFBX(meshAsset, path, "2017", "Meters", exportSettings.LODIndex, "binary", meshSet);

                    MeshMaterialCollection materials = new MeshMaterialCollection(
                        App.AssetManager.GetEbx(objMeshAsset),
                        new PointerRef()
                    );

                    ExportParameters(materials, objMeshAsset, texturePath, meshSet, xmlWriterMaterials);

                    hasExportedMesh[path] = true;
                }

                dynamic transform = smiData.Transform;
                if (offset != null)
                {
                    transform = Entities.Entity.MakeLinearTransform(
                        SharpDXUtils.FromLinearTransform(transform) *
                        SharpDXUtils.FromLinearTransform(offset)
                        );
                }

                xmlWriterMeshes.WriteElementString("Blueprint", objBlueprint.Name);
                WriteTransformToXML(xmlWriterMeshes, transform);
                xmlWriterMeshes.WriteEndElement();

                smiCount++;
                count++;
            }

            xmlWriterMeshes.WriteEndElement();
            xmlWriterMeshes.WriteElementString("StaticInstanceCount", count.ToString());
            xmlWriterMeshes.WriteStartElement("Objects");

            int instanceCount = 0;

            foreach (object entity in objects.Where(e => GameProfile.IsGW1
                ? (e is ReferenceObject || EbxHelper.Is(e, "ReferenceObjectData"))
                : (e is ObjectReferenceObject || EbxHelper.Is(e, "ObjectReferenceObjectData"))))
            {
                dynamic data = GameProfile.IsGW1
                    ? ((entity as ReferenceObject)?.Data ?? EbxHelper.As(entity, "ReferenceObjectData"))
                    : ((entity as ObjectReferenceObject)?.Data ?? EbxHelper.As(entity, "ObjectReferenceObjectData"));
                if (data.GetType().Name == "ObjectReferenceObjectData" || data.GetType().Name == "ReferenceObjectData")
                {
                    EbxAssetEntry objBlueprint = App.AssetManager.GetEbxEntry(data.Blueprint.External.FileGuid);

                    dynamic blueprintTransform = data.BlueprintTransform;

                    if (offset != null)
                    {
                        blueprintTransform = Entities.Entity.MakeLinearTransform(
                            SharpDXUtils.FromLinearTransform(blueprintTransform) *
                            SharpDXUtils.FromLinearTransform(offset)
                            );
                    }

                    if (ExportObjectBlueprint(objBlueprint, blueprintTransform, meshPath, texturePath, task, exporter))
                    {
                        objCount++;
                        instanceCount++;
                    }
                }
            }

            foreach (object entity in objects.Where(e => e is ReferenceObject || EbxHelper.Is(e, "ReferenceObjectData")))
            {
                dynamic data = (entity as ReferenceObject)?.Data ?? EbxHelper.As(entity, "ReferenceObjectData");

                EbxAssetEntry objBlueprint = App.AssetManager.GetEbxEntry(data.Blueprint.External.FileGuid);

                if (objBlueprint != null)
                {
                    dynamic blueprintTransform = data.BlueprintTransform;

                    if (offset != null)
                    {
                        blueprintTransform = Entities.Entity.MakeLinearTransform(
                            SharpDXUtils.FromLinearTransform(blueprintTransform) *
                            SharpDXUtils.FromLinearTransform(offset)
                            );
                    }

                    if (objBlueprint.Type == "ObjectBlueprint")
                    {
                        if (ExportObjectBlueprint(objBlueprint, blueprintTransform, meshPath, texturePath, task, exporter))
                        {
                            objCount++;
                            instanceCount++;
                        }

                        continue;
                    }

                    if (objBlueprint.Type != "SpatialPrefabBlueprint" || !exportSettings.ExportPrefabs)
                        continue;

                    xmlWriterMeshes.WriteStartElement("SpatialPrefabInstance");

                    EbxAsset asset = App.AssetManager.GetEbx(objBlueprint);
                    dynamic rootObject = asset.RootObject;

                    task.Update("SpatialPrefab " + objBlueprint.Name);

                    xmlWriterMeshes.WriteElementString("Blueprint", objBlueprint.Name);
                    WriteTransformToXML(xmlWriterMeshes, blueprintTransform);
                    xmlWriterMeshes.WriteEndElement();

                    ExportObjects(asset.Objects.ToList(), task, exporter, blueprintTransform);

                    // also export any lights in the prefab
                    foreach (var obj in asset.Objects)
                    {
                        if (EbxHelper.Is(obj, GameProfile.IsGW1 ? "PointLightEntityData" : "PbrSphereLightEntityData") && EbxHelper.As(obj, GameProfile.IsGW1 ? "PointLightEntityData" : "PbrSphereLightEntityData") is var light)
                        {
                            AssetDefinition assetDefinition = App.PluginManager.GetAssetDefinition(objBlueprint.Type) ?? new AssetDefinition();

                            string path = Path.Combine(lightingPath, objBlueprint.DisplayName);

                            if (!File.Exists(path + ".xml"))
                            {
                                assetDefinition.Export(objBlueprint, path + ".xml", "xml");
                            }

                            break;
                        }
                    }

                    objCount++;
                    instanceCount++;
                    spatialCount++;
                }
            }

            xmlWriterMeshes.WriteEndElement();
            xmlWriterMeshes.WriteElementString("ObjectCount", instanceCount.ToString());
        }

        private bool ExportObjectBlueprint(EbxAssetEntry objBlueprint, dynamic transform, string meshPath, string texturePath, FrostyTaskWindow task, FBXExporter exporter)
        {
            if (objBlueprint == null)
                return false;

            EbxAsset objAsset = App.AssetManager.GetEbx(objBlueprint, false);
            dynamic objRootAsset = objAsset.RootObject;

            EbxAssetEntry objMeshAsset;

            try
            {
                objMeshAsset = App.AssetManager.GetEbxEntry(objRootAsset.Object.Internal.Mesh.External.FileGuid);
            }
            catch { return false; }

            if (objMeshAsset == null)
                return false;

            task.Update("Object " + objMeshAsset.DisplayName);

            xmlWriterMeshes.WriteStartElement("ObjectInstance");
            xmlWriterMeshes.WriteElementString("Blueprint", objBlueprint.Name);
            WriteTransformToXML(xmlWriterMeshes, transform);

            string path = Path.Combine(meshPath, objBlueprint.DisplayName + "_mesh.fbx");

            EbxAsset meshAssetEbx = App.AssetManager.GetEbx(objMeshAsset);
            dynamic meshAsset = meshAssetEbx.RootObject;

            if (!hasExportedMesh.TryGetValue(path, out var _))
            {
                ResAssetEntry res = App.AssetManager.GetResEntry(meshAsset.MeshSetResource);
                var meshSet = App.AssetManager.GetResAs<Resources.MeshSet>(res);

                exporter.ExportFBX(meshAsset, path, "2017", "Meters", exportSettings.LODIndex, "binary", meshSet);

                MeshMaterialCollection materials = new MeshMaterialCollection(
                    App.AssetManager.GetEbx(objMeshAsset),
                    new PointerRef()
                );

                ExportParameters(materials, objMeshAsset, texturePath, meshSet, xmlWriterMaterials);

                hasExportedMesh[path] = true;
            }

            xmlWriterMeshes.WriteEndElement();

            return true;
        }

        private void WriteTransformToXML(XmlWriter xmlWriter, dynamic smiTransform)
        {
            xmlWriter.WriteStartElement("Transform");
            xmlWriter.WriteStartElement("LinearTransform");
            xmlWriter.WriteStartElement("right");
            WriteVec3ToXML(xmlWriter, smiTransform.right.x.ToString(), smiTransform.right.y.ToString(), smiTransform.right.z.ToString());
            xmlWriter.WriteEndElement();
            xmlWriter.WriteStartElement("up");
            WriteVec3ToXML(xmlWriter, smiTransform.up.x.ToString(), smiTransform.up.y.ToString(), smiTransform.up.z.ToString());
            xmlWriter.WriteEndElement();
            xmlWriter.WriteStartElement("forward");
            WriteVec3ToXML(xmlWriter, smiTransform.forward.x.ToString(), smiTransform.forward.y.ToString(), smiTransform.forward.z.ToString());
            xmlWriter.WriteEndElement();
            xmlWriter.WriteStartElement("trans");
            WriteVec3ToXML(xmlWriter, smiTransform.trans.x.ToString(), smiTransform.trans.y.ToString(), smiTransform.trans.z.ToString());
            xmlWriter.WriteEndElement();
            xmlWriter.WriteEndElement();
            xmlWriter.WriteEndElement();
        }

        private void WriteVec3ToXML(XmlWriter xmlWriter, string x, string y, string z)
        {
            xmlWriter.WriteStartElement("Vec3");
            xmlWriter.WriteElementString("x", x);
            xmlWriter.WriteElementString("y", y);
            xmlWriter.WriteElementString("z", z);
            xmlWriter.WriteEndElement();
        }

        private void WriteVec4ToXML(XmlWriter xmlWriter, string x, string y, string z, string w)
        {
            xmlWriter.WriteStartElement("Vec4");
            xmlWriter.WriteElementString("x", x);
            xmlWriter.WriteElementString("y", y);
            xmlWriter.WriteElementString("z", z);
            xmlWriter.WriteElementString("w", w);
            xmlWriter.WriteEndElement();
        }

        private void ExportParameters(MeshMaterialCollection materials, EbxAssetEntry meshAssetEbx, string path, Resources.MeshSet meshSet, XmlWriter xmlWriter)
        {
            try
            {
                dynamic meshAsset = EbxHelper.As(App.AssetManager.GetEbx(meshAssetEbx).RootObject, "MeshAsset");

                xmlWriter.WriteStartElement("Material");
                xmlWriter.WriteElementString("Name", meshAssetEbx.Name);

                var sections = meshSet.Lods[0].Sections;

                for (int i = 0; i < sections.Count; i++)
                {
                    var section = sections[i];
                    var material = materials[section.MaterialId];
                    
                    xmlWriter.WriteStartElement("Material");
                    xmlWriter.WriteElementString("Name", section.Name);

                    xmlWriter.WriteStartElement("VectorParameters");

                    foreach (var vectorParam in material.VectorParameters)
                    {
                        xmlWriter.WriteStartElement("Parameter");

                        xmlWriter.WriteElementString("ParameterName", vectorParam.ParameterName.ToString());
                        xmlWriter.WriteElementString("ParameterType", vectorParam.ParameterType.ToString());

                        xmlWriter.WriteStartElement("Value");
                        WriteVec4ToXML(xmlWriter, vectorParam.Value.x.ToString(), vectorParam.Value.y.ToString(), vectorParam.Value.z.ToString(), vectorParam.Value.w.ToString());
                        xmlWriter.WriteEndElement(); // Value

                        xmlWriter.WriteEndElement(); // Parameter
                    }

                    xmlWriter.WriteEndElement(); // VectorParameters

                    xmlWriter.WriteStartElement("TextureParameters");

                    foreach (var textureParam in material.TextureParameters)
                    {
                        xmlWriter.WriteStartElement("Parameter");
                        var textureRef = textureParam.Value;

                        Guid guid = textureRef.External.FileGuid;

                        EbxAssetEntry textureEntry = App.AssetManager.GetEbxEntry(guid);

                        EbxAsset textureAsset = App.AssetManager.GetEbx(textureEntry);
                        dynamic rootObjectTexture = textureAsset.RootObject;

                        ulong textureRes = rootObjectTexture.Resource;
                        ResAssetEntry resEntry = App.AssetManager.GetResEntry(textureRes);

                        Texture texture = App.AssetManager.GetResAs<Texture>(resEntry);

                        string name = textureEntry.DisplayName + ".png";
                        string finalPath = Path.Combine(path, name);

                        if (!File.Exists(finalPath))
                        {
                            textureExporter.Export(texture, finalPath, "*.png");
                        }

                        xmlWriter.WriteElementString("ParameterName", textureParam.ParameterName);
                        xmlWriter.WriteElementString("Value", textureEntry.DisplayName);

                        xmlWriter.WriteEndElement(); // Parameter
                    }

                    xmlWriter.WriteEndElement(); // TextureParameters

                    xmlWriter.WriteEndElement(); // Material
                }

                xmlWriter.WriteEndElement(); // Materials
            }
            catch (Exception ex)
            {
                App.Logger.LogError($"Failed to get a texture or vector paramater. Failed Asset: {meshAssetEbx.Name}. Exception: {ex.Message}");
            }
        }
    }
}
