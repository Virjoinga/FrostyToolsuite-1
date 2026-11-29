using Frosty.Core;
using FrostySdk;
using FrostySdk.Interfaces;
using FrostySdk.IO;
using FrostySdk.Managers.Entries;
using MeshSetPlugin.Fbx;
using MeshSetPlugin.Resources;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using Frosty.Core.Windows;
using Frosty.Hash;
using FrostySdk.Ebx;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Vortice.Mathematics;
using Node = MeshSetPlugin.MeshFbxDocument.Node;

namespace MeshSetPlugin
{
    #region -- Importer Exceptions --
    public class FBXImportInvalidLodCountException : Exception
    {
        public FBXImportInvalidLodCountException(int foundCount, int expectedCount)
            : base(string.Format("There was a mismatch in the amount of LODs defined in the imported file and existing mesh. Found {0}, Expected {1}. Make sure you follow the format of [section]:lod[index]", foundCount, expectedCount))
        {
        }
    }
    public class FBXImportInvalidSectionCountException : Exception
    {
        public FBXImportInvalidSectionCountException(int lodLevel)
            : base(string.Format("There was a mismatch in the amount of sections defined in the imported file for lod level {0} and existing mesh", lodLevel))
        {
        }
    }
    public class FBXImportInvalidMeshTypeException : Exception
    {
        public FBXImportInvalidMeshTypeException()
            : base(string.Format("Only rigid and skinned meshes are supported at this time"))
        {
        }
    }
    public class FBXImportMissingUvsException : Exception
    {
        public FBXImportMissingUvsException()
            : base(string.Format("Mesh must be exported with at least one UV channel"))
        {
        }
    }
    public class FBXImportMissingTangentsException : Exception
    {
        public FBXImportMissingTangentsException()
            : base(string.Format("Mesh must be exported with tangents/binormals"))
        {
        }
    }
    public class FBXImportUnimplementDataTypeException : Exception
    {
        public FBXImportUnimplementDataTypeException(VertexElementUsage usage)
            : base(string.Format("Mesh contains an unimplemented vertex data type '" + usage.ToString() + "'"))
        {
        }
    }
    public class FBXImportNoMeshesFoundException : Exception
    {
        public FBXImportNoMeshesFoundException(int lodLevel)
            : base(string.Format("Import file must contain at least one mesh at lod level " + lodLevel))
        {
        }
    }
    public class FBXImportWeightsThresholdException : Exception
    {
        public FBXImportWeightsThresholdException()
            : base(string.Format("Weights for any given vertex can not be below 0.002"))
        {
        }
    }
    public class FBXImportLodsVertexGroupException : Exception
    {
        public FBXImportLodsVertexGroupException()
            : base(string.Format("(LOD 1 - 5) Vertex groups must be limited to eight for any given vertex. Blender: Object > Clean-Up > Limit Total Vertex Groups > Limit > 8"))
        {
        }
    }
    public class FBXImportVertexGroupException : Exception
    {
        public FBXImportVertexGroupException()
            : base(string.Format("(LOD 0) Vertex groups must be limited to eight for any given vertex. Blender: Object > Clean-Up > Limit Total Vertex Groups > Limit > 8"))
        {
        }
    }

    public class FBXImportMissingWeightException : Exception
    {
        public FBXImportMissingWeightException(string sectionName)
            : base(string.Format("Encountered face on imported object {0} without any bone assigned. Make sure your model is fully skinned", sectionName))
        {
        }
    }
    public class FBXImportMissingWeightsException : Exception
    {
        public FBXImportMissingWeightsException()
            : base(string.Format("Mesh must be exported with valid weights"))
        {
        }
    }
    #endregion

    public class FBXImporter
    {
        public float Scale { get; set; } = 1.0f;
        public int XAxis { get; set; } = 0;
        public int YAxis { get; set; } = 1;
        public int ZAxis { get; set; } = 2;
        public float FlipZ { get; set; } = 1.0f;

        private MeshSet m_meshSet;
        private List<ShaderBlockDepot> m_shaderBlockDepots;
        private ResAssetEntry m_resEntry;
        private ILogger m_logger;
        private FrostyMeshImportSettings m_settings;

        public FBXImporter(ILogger inLogger)
        {
            m_logger = inLogger;
        }

        public void ImportFBX(string filename, MeshSet inMeshSet, EbxAsset asset, EbxAssetEntry entry, FrostyMeshImportSettings inSettings, FrostyTaskWindow task)
        {
            ulong resRid = ((dynamic)asset.RootObject).MeshSetResource;
            m_resEntry = App.AssetManager.GetResEntry(resRid);

            if (ProfilesLibrary.IsLoaded(ProfileVersion.PlantsVsZombiesBattleforNeighborville))
            {
                ImportNeighborvilleFbx(filename, m_resEntry, entry, inSettings, task);
                return;
            }

            m_settings = inSettings;
            m_meshSet = inMeshSet;

            m_shaderBlockDepots = new List<ShaderBlockDepot>();
            if (ProfilesLibrary.IsLoaded(ProfileVersion.StarWarsBattlefrontII))
            {
                // collect every shader block depot that is used by this mesh
                string path = "/" + entry.Filename.ToLower();
                foreach (ResAssetEntry sbeEntry in App.AssetManager.EnumerateRes(resType: (uint)ResourceType.ShaderBlockDepot))
                {
                    if (sbeEntry.Name.Contains(path))
                    {
                        m_shaderBlockDepots.Add(App.AssetManager.GetResAs<ShaderBlockDepot>(sbeEntry));
                    }
                }
            }

            if (m_meshSet.Type != MeshType.MeshType_Rigid && m_meshSet.Type != MeshType.MeshType_Skinned)
            {
                throw new FBXImportInvalidMeshTypeException();
            }

            // @hack
            entry.LinkedAssets.Clear();
            m_resEntry.LinkedAssets.Clear();

            using (FbxManager manager = new FbxManager())
            {
                FbxIOSettings fbxSettings = new FbxIOSettings(manager, FbxIOSettings.IOSROOT);
                manager.SetIOSettings(fbxSettings);

                FbxScene scene = new FbxScene(manager, "");
                LoadScene(manager, scene, filename);

                List<FbxNode>[] lodNodes = new List<FbxNode>[7];
                int lodCount = 0;

                // look nodes
                foreach (FbxNode child in scene.RootNode.Children)
                {
                    string nodeName = child.Name.ToLower();
                    if (nodeName.Contains("lod"))
                    {
                        if (nodeName.Contains(":"))
                        {
                            // flat hierarchy, contains section:lod names
                            nodeName = nodeName.Substring(nodeName.Length - 1);
                            int lodIndex = -1;

                            if (int.TryParse(nodeName, out lodIndex))
                            {
                                if (lodNodes[lodIndex] == null)
                                {
                                    lodNodes[lodIndex] = new List<FbxNode>();
                                    lodCount++;
                                }
                                lodNodes[lodIndex].Add(child);
                            }
                        }
                        else
                        {
                            // standard hierarchy
                            nodeName = nodeName.Substring(nodeName.Length - 1);
                            int lodIndex = -1;

                            if (int.TryParse(nodeName, out lodIndex))
                            {
                                if (lodNodes[lodIndex] == null)
                                {
                                    lodNodes[lodIndex] = new List<FbxNode>();
                                    lodCount++;
                                }
                                lodNodes[lodIndex].AddRange(child.Children);
                            }
                        }
                    }
                }

                if (lodCount < m_meshSet.Lods.Count)
                {
                    throw new FBXImportInvalidLodCountException(lodCount, m_meshSet.Lods.Count);
                }

                // process each lod
                bool hasDepth = m_meshSet.Lods[0].Sections.Any(s =>
                    m_meshSet.Lods[0].IsSectionInCategory(s, MeshSubsetCategory.MeshSubsetCategory_ZOnly) && string.IsNullOrEmpty(s.Name)) && !m_settings.KillDepthSections;

                Dictionary<string, Guid> materialShaderMap = new Dictionary<string, Guid>();

                if (hasDepth)
                {
                    foreach (PointerRef matRef in ((dynamic)asset.RootObject).Materials)
                    {
                        string id = ((dynamic)matRef.Internal).__Id;
                        Guid matGuid = ((dynamic)matRef.Internal).Shader.Shader.External.FileGuid;

                        materialShaderMap[id] = matGuid;
                    }
                }

                FbxGeometryConverter converter = new FbxGeometryConverter(manager);

                int progress = 0;

                for (int i = 0; i < m_meshSet.Lods.Count; i++)
                {
                    List<FbxNode> depthNodes = new List<FbxNode>();

                    if (hasDepth)
                    {
                        task.Update($"Creating depth section for LOD {i}", progress += 10);

                        if (materialShaderMap.Count > 0 && !m_settings.SingleDepthSection)
                        {
                            Dictionary<Guid, List<FbxNode>> shaderGroups = new Dictionary<Guid, List<FbxNode>>();

                            foreach (FbxNode node in lodNodes[i])
                            {
                                string nodeName = node.Name;
                                if (nodeName.Contains(':'))
                                {
                                    nodeName = nodeName.Remove(nodeName.IndexOf(':'));
                                }

                                if (materialShaderMap.TryGetValue(nodeName, out Guid shaderGuid))
                                {
                                    if (!shaderGroups.ContainsKey(shaderGuid))
                                    {
                                        shaderGroups[shaderGuid] = new List<FbxNode>();
                                    }

                                    shaderGroups[shaderGuid].Add(node);
                                }
                            }

                            foreach (var group in shaderGroups.Values)
                            {
                                depthNodes.Add(converter.MergeMeshes(group, scene));
                            }
                        }
                        else
                        {
                            depthNodes.Add(converter.MergeMeshes(lodNodes[i], scene));
                        }
                    }

                    task.Update($"Processing LOD {i}", progress += hasDepth ? 5 : 15);
                    ProcessLod(lodNodes[i], i, depthNodes);
                }
            }

            m_meshSet.FullName = m_resEntry.Name;

            // modify resource
            App.AssetManager.ModifyRes(resRid, m_meshSet);
            entry.LinkAsset(m_resEntry);
        }

        private float CubeMapFaceID(float inX, float inY, float inZ)
        {
            if (Math.Abs(inZ) >= Math.Abs(inX) && Math.Abs(inZ) >= Math.Abs(inY))
            {
                return (inZ < 0.0f) ? 5.0f : 4.0f; // faceID
            }

            if (Math.Abs(inY) >= Math.Abs(inX))
            {
                return (inY < 0.0f) ? 3.0f : 2.0f; // faceID
            }

            return (inX < 0.0f) ? 1.0f : 0.0f; // faceID
        }

        private int FindGreatestComponent(Quaternion quat)
        {
            int xyzIndex = (int)(CubeMapFaceID(quat.X, quat.Y, quat.Z) * 0.5f);
            const int wIndex = 3;

            bool wBiggest = Math.Abs(quat.W) > Math.Max(Math.Abs(quat.X), Math.Max(Math.Abs(quat.Y), Math.Abs(quat.Z)));
            return (wBiggest) ? wIndex : xyzIndex;
        }

        private void LoadScene(FbxManager manager, FbxScene scene, string filename)
        {
            FbxManager.GetFileFormatVersion(out int major, out int minor, out int revision);

            using (FbxImporter importer = new FbxImporter(manager, ""))
            {
                if (!importer.Initialize(filename, -1, manager.GetIOSettings()))
                {
                    // unable to continue, most likely invalid file version
                    string errorString = importer.Status.ErrorString;
                    m_logger.Log(errorString);
                    return;
                }

                importer.GetFileVersion(out int fileMajor, out int fileMinor, out int fileRevision);

                if (importer.IsFBX())
                {
                    // try to import
                    bool status = importer.Import(scene);
                    if (!status)
                    {
                        // failed
                        m_logger.Log(importer.Status.ErrorString);
                        return;
                    }
                }
            }

            FbxDocumentInfo info = scene.SceneInfo;
        }

        private void ProcessLod(List<FbxNode> nodes, int lodIndex, List<FbxNode> depthNodes)
        {
            MeshSetLod meshLod = m_meshSet.Lods[lodIndex];
            List<FbxNode> sectionNodes = new List<FbxNode>();

            foreach (FbxNode child in nodes)
            {
                FbxNodeAttribute attr = child.GetNodeAttribute(FbxNodeAttribute.EType.eMesh);
                if (attr != null)
                {
                    sectionNodes.Add(child);
                }
            }

            if (sectionNodes.Count == 0)
            {
                throw new FBXImportNoMeshesFoundException(lodIndex);
            }

            List<MeshSetSection> meshSections = new List<MeshSetSection>();
            List<MeshSetSection> depthSections = new List<MeshSetSection>();
            List<MeshSetSection> shadowSections = new List<MeshSetSection>();

            foreach (MeshSetSection meshSection in meshLod.Sections)
            {
                if (!string.IsNullOrEmpty(meshSection.Name))
                {
                    meshSections.Add(meshSection);
                }
                else
                {
                    if (meshLod.IsSectionInCategory(meshSection, MeshSubsetCategory.MeshSubsetCategory_ZOnly))
                    {
                        depthSections.Add(meshSection);
                    }
                    else
                    {
                        shadowSections.Add(meshSection);
                    }
                }
            }

            List<FbxNode> sectionNodeMapping = new List<FbxNode>();
            List<FbxNode> unclaimedNodes = new List<FbxNode>();
            List<FbxNode> allNodes = new List<FbxNode>();
            sectionNodeMapping.AddRange(new FbxNode[meshSections.Count]);

            foreach (var node in sectionNodes)
            {
                string sectionName = node.Name;
                if (sectionName.Contains(':'))
                {
                    // remove the lod portion of the name
                    sectionName = sectionName.Remove(sectionName.IndexOf(':'));
                }

                int idx = meshSections.FindIndex((a) => a.Name == sectionName);
                if (idx != -1 && sectionNodeMapping[idx] == null)
                {
                    sectionNodeMapping[idx] = node;
                }
                else
                {
                    unclaimedNodes.Add(node);
                }
            }

            List<byte[]> sectionsVertices = new List<byte[]>();
            List<List<uint>> sectionsIndices = new List<List<uint>>();
            uint vertexBufferSize = 0;
            uint totalIndices = 0;

            // clear out old bones
            meshLod.ClearBones();

            // process each mesh renderable section first
            for (int i = 0; i < sectionNodeMapping.Count; i++)
            {
                var node = sectionNodeMapping[i];
                int sectionIndex = meshLod.Sections.IndexOf(meshSections[i]);

                if (node == null)
                {
                    if (unclaimedNodes.Count > 0)
                    {
                        node = unclaimedNodes.First();
                        unclaimedNodes.RemoveAt(0);
                    }
                    else
                    {
                        // kill section
                        meshSections[i].VertexCount = 0;
                        meshSections[i].PrimitiveCount = 0;
                        meshSections[i].VertexOffset = 0;
                        meshSections[i].StartIndex = 0;
                        continue;
                    }
                }

                MemoryStream vertices = new MemoryStream();
                List<uint> indices = new List<uint>();

                ProcessSection(new FbxNode[] { node }, meshLod, sectionIndex, vertices, indices, vertexBufferSize, ref totalIndices);

                sectionsVertices.Add(vertices.ToArray());
                sectionsIndices.Add(indices);

                vertexBufferSize += (uint)vertices.Length;
                vertices.Dispose();

                allNodes.Add(node);
            }

            // depth sections
            for (int i = 0; i < depthSections.Count; i++)
            {
                int sectionIndex = meshLod.Sections.IndexOf(depthSections[i]);

                if (i < depthNodes.Count)
                {
                    MemoryStream vertices = new MemoryStream();
                    List<uint> indices = new List<uint>();

                    ProcessSection(new FbxNode[] { depthNodes[i] }, meshLod, sectionIndex, vertices, indices, vertexBufferSize, ref totalIndices);

                    sectionsVertices.Add(vertices.ToArray());
                    sectionsIndices.Add(indices);

                    vertexBufferSize += (uint)vertices.Length;
                    vertices.Dispose();
                }
                else
                {
                    // kill section
                    depthSections[i].VertexCount = 0;
                    depthSections[i].PrimitiveCount = 0;
                    depthSections[i].VertexOffset = 0;
                    depthSections[i].StartIndex = 0;
                }
            }

            // shadow sections
            for (int i = 0; i < shadowSections.Count; i++)
            {
                int sectionIndex = meshLod.Sections.IndexOf(shadowSections[i]);

                if (i == 0)
                {
                    MemoryStream vertices = new MemoryStream();
                    List<uint> indices = new List<uint>();

                    ProcessSection(allNodes.ToArray(), meshLod, sectionIndex, vertices, indices, vertexBufferSize, ref totalIndices);

                    sectionsVertices.Add(vertices.ToArray());
                    sectionsIndices.Add(indices);

                    vertexBufferSize += (uint)vertices.Length;
                    vertices.Dispose();
                }
                else
                {
                    // kill section
                    shadowSections[i].VertexCount = 0;
                    shadowSections[i].PrimitiveCount = 0;
                    shadowSections[i].VertexOffset = 0;
                    shadowSections[i].StartIndex = 0;
                }
            }

            if (ProfilesLibrary.IsLoaded(ProfileVersion.StarWarsBattlefrontII))
            {
                // update shader block depot mesh parameters
                foreach (var depot in m_shaderBlockDepots)
                {
                    var sbe = depot.GetSectionEntry(lodIndex);
                    for (int i = 0; i < meshLod.Sections.Count; i++)
                    {
                        MeshParamDbBlock meshParams = sbe.GetMeshParams(i);
                        if (meshParams != null)
                        {
                            meshParams.SetParameterValue("!primitiveCount", meshLod.Sections[i].PrimitiveCount);
                            meshParams.SetParameterValue("!vertexStreamOffsets0", meshLod.Sections[i].VertexOffset);
                            meshParams.SetParameterValue("!startIndex", meshLod.Sections[i].StartIndex);
                            meshParams.IsModified = true;
                        }
                    }

                    App.AssetManager.ModifyRes(depot.ResourceId, depot);
                    m_resEntry.LinkAsset(App.AssetManager.GetResEntry(depot.ResourceId));
                }
            }

            bool largeIndexBuffer = false;
            foreach (var section in meshLod.Sections)
            {
                if (section.VertexCount > 65535)
                {
                    largeIndexBuffer = true;
                    break;
                }
            }

            // write out new chunk/inline data
            using (NativeWriter writer = new NativeWriter(new MemoryStream()))
            {
                foreach (byte[] buffer in sectionsVertices)
                {
                    writer.Write(buffer);
                }

                writer.WritePadding(0x10);
                meshLod.VertexBufferSize = (uint)writer.Position;
                foreach (List<uint> buffer in sectionsIndices)
                {
                    foreach (uint index in buffer)
                    {
                        if (largeIndexBuffer)
                        {
                            writer.Write(index);
                        }
                        else
                        {
                            writer.Write((ushort)index);
                        }
                    }
                }
                writer.WritePadding(0x10);
                meshLod.IndexBufferSize = (uint)(writer.Position - meshLod.VertexBufferSize);
                meshLod.SetIndexBufferFormatSize((largeIndexBuffer) ? 4 : 2);

                if (meshLod.ChunkId != Guid.Empty)
                {
                    // modify the chunk
                    App.AssetManager.ModifyChunk(meshLod.ChunkId, writer.ToByteArray());

                    ChunkAssetEntry chunkEntry = App.AssetManager.GetChunkEntry(meshLod.ChunkId);
                    m_resEntry.LinkAsset(chunkEntry);
                }
                else
                {
                    // modify inline data
                    meshLod.SetInlineData(writer.ToByteArray());
                }
            }
        }

        private void ProcessSection(FbxNode[] sectionNodes, MeshSetLod meshLod, int sectionIndex, MemoryStream verticesBuffer, List<uint> indicesBuffer, uint vertexOffset, ref uint startIndex)
        {
            MeshSetSection meshSection = meshLod.Sections[sectionIndex];
            uint indexOffset = 0;

            meshSection.VertexOffset = vertexOffset;
            meshSection.StartIndex = startIndex;

            meshSection.VertexCount = 0;
            meshSection.PrimitiveCount = 0;

            List<ushort> boneList = new List<ushort>();
            List<string> boneNames = new List<string>();
            List<string> procBones = new List<string>();

            // load in skeleton
            dynamic skeleton = null;
            if (m_settings != null && m_settings.SkeletonAsset != "")
            {
                skeleton = App.AssetManager.GetEbx(App.AssetManager.GetEbxEntry(m_settings.SkeletonAsset)).RootObject;
            }

            // collect bones first
            foreach (FbxNode sectionNode in sectionNodes)
            {
                if (sectionNode == null)
                {
                    continue;
                }

                FbxNodeAttribute attr = sectionNode.GetNodeAttribute(FbxNodeAttribute.EType.eMesh);
                FbxMesh fmesh = new FbxMesh(attr);
                FbxSkin fskin = (fmesh.GetDeformerCount(FbxDeformer.EDeformerType.eSkin) != 0)
                    ? new FbxSkin(fmesh.GetDeformer(0, FbxDeformer.EDeformerType.eSkin))
                    : null;

                if (fskin != null)
                {
                    // collect any procedural bones
                    foreach (FbxCluster cluster in fskin.Clusters)
                    {
                        FbxNode bone = cluster.GetLink();
                        if (bone.Name.StartsWith("PROC"))
                        {
                            if (!procBones.Contains(bone.Name))
                            {
                                procBones.Add(bone.Name);
                            }
                        }
                    }

                    VertexElementFormat boneIndicesFormat = meshSection.GeometryDeclDesc[0].Elements.FirstOrDefault(elem => elem.Usage == VertexElementUsage.BoneIndices).Format;

                    // MEC/BF1/SWBF2/BFV/Anthem/FIFA19/FIFA20/BFN/SWS
                    //if (ProfilesLibrary.IsLoaded(ProfileVersion.MirrorsEdgeCatalyst, ProfileVersion.Fifa17, ProfileVersion.Fifa18,
                    //    ProfileVersion.Battlefield5, ProfileVersion.StarWarsBattlefrontII, ProfileVersion.Madden19,
                    //    ProfileVersion.Fifa19, ProfileVersion.Anthem, ProfileVersion.Madden20,
                    //    ProfileVersion.Fifa20, ProfileVersion.StarWarsSquadrons))
                    if (boneIndicesFormat == VertexElementFormat.UShort4)
                    {
                        // ushort/uint, can handle long lists so just put all bones into sections
                        for (int i = 0; i < skeleton.BoneNames.Count; i++)
                        {
                            if (!boneList.Contains((ushort)i))
                            {
                                boneList.Add((ushort)i);
                                boneNames.Add(skeleton.BoneNames[i]);
                            }
                        }
                    }
                    else
                    {
                        // byte, can only handle sublists, so only obtain bones used
                        foreach (FbxCluster cluster in fskin.Clusters)
                        {
                            if (cluster.ControlPointIndicesCount == 0)
                            {
                                continue;
                            }

                            FbxNode bone = cluster.GetLink();
                            ushort idx = (ushort)skeleton.BoneNames.IndexOf(bone.Name);

                            if (!boneList.Contains(idx))
                            {
                                boneList.Add(idx);
                                boneNames.Add(skeleton.BoneNames[idx]);
                            }
                        }
                    }

                    foreach (string bone in procBones)
                    {
                        ushort boneIdx = ushort.Parse(bone.Replace("PROC_Bone", ""));
                        for (int i = 0; i <= boneIdx; i++)
                        {
                            if (!boneList.Contains((ushort)(skeleton.BoneNames.Count + i)))
                            {
                                boneList.Add((ushort)(skeleton.BoneNames.Count + i));
                                boneNames.Add("PROC_Bone" + i);
                            }
                        }
                    }
                }
            }

            ushort[] boneListArray = boneList.ToArray();
            string[] boneNamesArray = boneNames.ToArray();
            Array.Sort(boneListArray, boneNamesArray);

            meshSection.SetBones(boneListArray);
            meshLod.AddBones(boneListArray, boneNamesArray);

            boneList.Clear();
            boneList.AddRange(boneListArray);

            foreach (FbxNode sectionNode in sectionNodes)
            {
                if (sectionNode == null)
                {
                    continue;
                }

                // obtain the mesh component of the node
                FbxNodeAttribute attr = sectionNode.GetNodeAttribute(FbxNodeAttribute.EType.eMesh);
                FbxMesh fmesh = new FbxMesh(attr);
                FbxSkin fskin = (fmesh.GetDeformerCount(FbxDeformer.EDeformerType.eSkin) != 0)
                    ? new FbxSkin(fmesh.GetDeformer(0, FbxDeformer.EDeformerType.eSkin))
                    : null;

                // check for mandatory UVs/tangents/binormals
                if (fmesh.GetElementUV(0, FbxLayerElement.EType.eUnknown) == null)
                {
                    throw new FBXImportMissingUvsException();
                }

                if (fmesh.GetElementTangent(0) == null || fmesh.GetElementBinormal(0) == null)
                {
                    throw new FBXImportMissingTangentsException();
                }

                Matrix4x4 sectionMatrix = new FbxMatrix(sectionNode.EvaluateGlobalTransform()).ToSharpDX();

                List<List<ushort>> boneIndices = new List<List<ushort>>();
                List<List<byte>> boneWeights = new List<List<byte>>();
                int totalBoneInfluences = 0;

                // grab all the indices/weights from the skin clusters
                if (fskin != null)
                {
                    // collect all indices and weights
                    foreach (FbxCluster cluster in fskin.Clusters)
                    {
                        if (cluster.ControlPointIndicesCount == 0)
                        {
                            continue;
                        }

                        int[] tmpIndices = cluster.GetControlPointIndices();
                        double[] tmpWeights = cluster.GetControlPointWeights();

                        FbxNode bone = cluster.GetLink();
                        ushort boneIdx = 0xFFFF;

                        if (procBones.Contains(bone.Name))
                        {
                            // append 0x8000 to proc bones
                            boneIdx = (ushort)(0x8000 | ushort.Parse(bone.Name.Replace("PROC_Bone", "")));
                        }
                        else
                        {
                            boneIdx = (ushort)skeleton.BoneNames.IndexOf(bone.Name);
                            boneIdx = (ushort)boneList.IndexOf(boneIdx);
                        }

                        for (int i = 0; i < tmpIndices.Length; i++)
                        {
                            int idx = tmpIndices[i];
                            while (boneIndices.Count <= idx)
                            {
                                boneIndices.Add(new List<ushort>());
                                boneWeights.Add(new List<byte>());
                            }

                            if (((byte)Math.Round(tmpWeights[i] * 255.0)) > 0)
                            {
                                boneIndices[idx].Add(boneIdx);
                                boneWeights[idx].Add((byte)Math.Round(tmpWeights[i] * 255.0));
                            }
                        }
                    }

                    totalBoneInfluences = meshSection.BonesPerVertex;
                }

                // Write vertices into a temp import buffer, checking to see if there is a matching vertex already
                // stored, if so, return existing index,otherwise add new vertex and return the new index, this should reduce the
                // redundant vertices, but also ensure that vertices are duplicated in places where normals or UVs may differ

                List<DbObject> vertices = new List<DbObject>();
                vertices.AddRange(new DbObject[fmesh.ControlPointsCount]);

                List<int>[] indexToVertexMap = new List<int>[fmesh.ControlPointsCount];
                List<int> indices = new List<int>();
                IntPtr buffer = fmesh.GetControlPoints();
                int foundBoneInfluences = 0;

                for (int i = 0; i < fmesh.PolygonCount; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        //int index = (i * 3) + j;
                        int vertexIndex = fmesh.GetPolygonIndex(i, j);
                        DbObject vertex = DbObject.CreateObject();

                        Vector4 position;
                        Vector3 normal;
                        Vector3 tangent;
                        Vector3 binormal;
                        ushort[] finalBoneIndices = null;
                        byte[] finalBoneWeights = null;

                        // position
                        unsafe
                        {
                            double* pointsPtr = (double*)(buffer + (vertexIndex * 32));
                            position = new Vector4((float)pointsPtr[XAxis] * Scale, (float)pointsPtr[YAxis] * Scale, (float)(pointsPtr[ZAxis] * FlipZ) * Scale, 1.0f);
                        }

                        // normal
                        {
                            FbxLayerElementNormal layerElemNormal = fmesh.GetElementNormal(0);
                            int mappingIndex = (layerElemNormal.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (i * 3) + j;
                            int actualIndex = mappingIndex;
                            if (layerElemNormal.ReferenceMode != EReferenceMode.eDirect)
                            {
                                layerElemNormal.IndexArray.GetAt(mappingIndex, out actualIndex);
                            }

                            layerElemNormal.DirectArray.GetAt(actualIndex, out Vector4 tmp);
                            normal = new Vector3(tmp[XAxis], tmp[YAxis], tmp[ZAxis] * FlipZ);
                        }

                        // tangent
                        {
                            FbxLayerElementTangent layerElemTangent = fmesh.GetElementTangent(0);
                            int mappingIndex = (layerElemTangent.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (i * 3) + j;
                            int actualIndex = mappingIndex;
                            if (layerElemTangent.ReferenceMode != EReferenceMode.eDirect)
                            {
                                layerElemTangent.IndexArray.GetAt(mappingIndex, out actualIndex);
                            }

                            layerElemTangent.DirectArray.GetAt(actualIndex, out Vector4 tmp);
                            tangent = new Vector3(tmp[XAxis], tmp[YAxis], tmp[ZAxis] * FlipZ);
                        }

                        // binormal
                        {
                            FbxLayerElementBinormal layerElemBinormal = fmesh.GetElementBinormal(0);
                            int mappingIndex = (layerElemBinormal.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (i * 3) + j;
                            int actualIndex = mappingIndex;
                            if (layerElemBinormal.ReferenceMode != EReferenceMode.eDirect)
                            {
                                layerElemBinormal.IndexArray.GetAt(mappingIndex, out actualIndex);
                            }

                            layerElemBinormal.DirectArray.GetAt(actualIndex, out Vector4 tmp);
                            binormal = new Vector3(tmp[XAxis], tmp[YAxis], tmp[ZAxis] * FlipZ);
                        }

                        // indices/weights
                        if (fskin != null)
                        {
                            List<ushort> localBoneIndices = new List<ushort>();
                            List<byte> localBoneWeights = new List<byte>();

                            // sort indices/weights by biggest influence
                            var boneIndicesAndWeights = boneIndices[vertexIndex].Select((boneIndex, z) => new { boneIndex, boneWeight = boneWeights[vertexIndex][z] });
                            boneIndicesAndWeights = boneIndicesAndWeights.OrderByDescending(a => a.boneWeight);

                            localBoneIndices.AddRange(boneIndicesAndWeights.Select(a => a.boneIndex));
                            localBoneWeights.AddRange(boneIndicesAndWeights.Select(a => a.boneWeight));

                            foundBoneInfluences = (localBoneIndices.Count > foundBoneInfluences) ? localBoneIndices.Count : foundBoneInfluences;

                            if (localBoneIndices.Count > 0)
                            {
                                while (localBoneIndices.Count > totalBoneInfluences)
                                {
                                    // remove the lowest influence bones
                                    localBoneIndices.RemoveRange(totalBoneInfluences, localBoneIndices.Count - totalBoneInfluences);
                                    localBoneWeights.RemoveRange(totalBoneInfluences, localBoneWeights.Count - totalBoneInfluences);
                                }
                            }
                            else
                            {
                                throw new FBXImportMissingWeightsException();
                            }

                            if (localBoneIndices.Count == 0)
                                throw new FBXImportMissingWeightException(sectionNode.Name);



                            int totalWeight = 0;
                            for (int k = 0; k < localBoneWeights.Count; k++)
                            {
                                totalWeight += localBoneWeights[k];
                            }

                            if (totalWeight != 255)
                            {
                                // normalize remaining weights across the range
                                for (int k = 0; k < localBoneWeights.Count; k++)
                                {
                                    localBoneWeights[k] = (byte)(Math.Round((localBoneWeights[k] / (double)totalWeight) * 255));
                                    if (localBoneWeights[k] <= 0)
                                    {
                                        localBoneIndices[k] = 0;
                                    }
                                }

                                totalWeight = 0;
                                int maxWeight = 0;
                                int maxIndex = -1;

                                for (int k = 0; k < localBoneWeights.Count; k++)
                                {
                                    totalWeight += localBoneWeights[k];
                                    if (localBoneWeights[k] > maxWeight)
                                    {
                                        maxWeight = localBoneWeights[k];
                                        maxIndex = k;
                                    }
                                }
                                if (totalWeight > 0 && totalWeight != 255)
                                {
                                    localBoneWeights[maxIndex] = (byte)(maxWeight + (255 - totalWeight));
                                }

                                else if (totalWeight == 0 && fmesh.ElementVertexColorCount <= 1)
                                {
                                    //System.ArgumentOutOfRangeException | If Vertex Group per Vertex > 8 (LOD 1 - 5)
                                    throw new FBXImportLodsVertexGroupException();
                                }
                                else if (totalWeight == 0 && fmesh.ElementVertexColorCount > 1)
                                {
                                    //System.ArgumentOutOfRangeException | Weights for any given vertex can not be below 0.002
                                    throw new FBXImportWeightsThresholdException();
                                }
                            }

                            // sort by bone indices
                            finalBoneIndices = localBoneIndices.ToArray();
                            finalBoneWeights = localBoneWeights.ToArray();
                            Array.Sort(finalBoneIndices, finalBoneWeights);

                            localBoneIndices.Clear();
                            localBoneWeights.Clear();

                            // resize arrays to hold exactly 8
                            int origCount = finalBoneIndices.Length;
                            for (int z = 0; z < 8 - origCount; z++)
                            {
                                localBoneIndices.Add(finalBoneIndices[0]);
                            }

                            localBoneIndices.AddRange(finalBoneIndices);

                            if (origCount <= 8)
                            {
                                localBoneWeights.AddRange(new byte[8 - origCount]);
                            }
                            else
                            {
                                //System.OverflowException | If Vertex Group per Vertex > 8 (LOD 0)
                                throw new FBXImportVertexGroupException();
                            }

                            localBoneWeights.AddRange(finalBoneWeights);

                            // finalize
                            finalBoneIndices = localBoneIndices.ToArray();
                            finalBoneWeights = localBoneWeights.ToArray();
                        }

                        vertex.SetValue("Pos", position);
                        vertex.SetValue("Binormal", binormal);
                        vertex.SetValue("Normal", normal);
                        vertex.SetValue("Tangent", tangent);

                        // add mandatory UV channel
                        {
                            FbxLayerElementUV layerUV = fmesh.GetElementUV(0, FbxLayerElement.EType.eUnknown);
                            if (layerUV != null)
                            {
                                int mappingIndex = (layerUV.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (i * 3) + j;
                                int actualIndex = mappingIndex;
                                if (layerUV.ReferenceMode != EReferenceMode.eDirect)
                                {
                                    layerUV.IndexArray.GetAt(mappingIndex, out actualIndex);
                                }

                                layerUV.DirectArray.GetAt(actualIndex, out Vector2 uv);
                                vertex.SetValue("TexCoord" + 0, uv);
                            }
                        }

                        foreach (GeometryDeclarationDesc.Element elem in meshSection.GeometryDeclDesc[0].Elements)
                        {
                            switch (elem.Usage)
                            {
                                case VertexElementUsage.BoneIndices: vertex.SetValue("BoneIndices", finalBoneIndices); break;
                                case VertexElementUsage.BoneWeights: vertex.SetValue("BoneWeights", finalBoneWeights); break;

                                case VertexElementUsage.Color0:
                                    {
                                        FbxLayerElementVertexColor vc = fmesh.GetElementVertexColor(0);
                                        if (vc != null)
                                        {
                                            int mappingIndex = (vc.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (i * 3) + j;
                                            int actualIndex = mappingIndex;
                                            if (vc.ReferenceMode != EReferenceMode.eDirect)
                                            {
                                                vc.IndexArray.GetAt(mappingIndex, out actualIndex);
                                            }

                                            vc.DirectArray.GetAt(actualIndex, out ColorBgra color);
                                            vertex.SetValue("Color0", color);
                                        }
                                    }
                                    break;

                                case VertexElementUsage.Color1:
                                    {
                                        FbxLayerElementVertexColor vc = fmesh.GetElementVertexColor(1);
                                        if (vc != null)
                                        {
                                            int mappingIndex = (vc.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (i * 3) + j;
                                            int actualIndex = mappingIndex;
                                            if (vc.ReferenceMode != EReferenceMode.eDirect)
                                            {
                                                vc.IndexArray.GetAt(mappingIndex, out actualIndex);
                                            }

                                            vc.DirectArray.GetAt(actualIndex, out ColorBgra color);
                                            vertex.SetValue("Color1", color);
                                        }
                                    }
                                    break;

                                case VertexElementUsage.MaskUv:
                                    {
                                        FbxLayerElementUV layerUV = fmesh.GetElementUV("MaskUv");
                                        if (layerUV != null)
                                        {
                                            int mappingIndex = (layerUV.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (i * 3) + j;
                                            int actualIndex = mappingIndex;
                                            if (layerUV.ReferenceMode != EReferenceMode.eDirect)
                                            {
                                                layerUV.IndexArray.GetAt(mappingIndex, out actualIndex);
                                            }

                                            layerUV.DirectArray.GetAt(actualIndex, out Vector2 uv);
                                            vertex.SetValue("MaskUv", uv);
                                        }
                                    }
                                    break;

                                case VertexElementUsage.Delta:
                                    {
                                        FbxLayerElementVertexColor layerColor = fmesh.GetElementVertexColor("Delta");
                                        if (layerColor != null)
                                        {
                                            int mappingIndex = (layerColor.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (i * 3) + j;
                                            int actualIndex = mappingIndex;
                                            if (layerColor.ReferenceMode != EReferenceMode.eDirect)
                                            {
                                                layerColor.IndexArray.GetAt(mappingIndex, out actualIndex);
                                            }

                                            layerColor.DirectArray.GetAt(actualIndex, out ColorBgra color);
                                            vertex.SetValue("Delta", color);
                                        }
                                    }
                                    break;

                                case VertexElementUsage.BlendWeights:
                                    {
                                        FbxLayerElementVertexColor layerColor = fmesh.GetElementVertexColor("BlendWeights");
                                        if (layerColor != null)
                                        {
                                            int mappingIndex = (layerColor.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (i * 3) + j;
                                            int actualIndex = mappingIndex;
                                            if (layerColor.ReferenceMode != EReferenceMode.eDirect)
                                            {
                                                layerColor.IndexArray.GetAt(mappingIndex, out actualIndex);
                                            }

                                            layerColor.DirectArray.GetAt(actualIndex, out ColorBgra color);
                                            vertex.SetValue("BlendWeights", color.R / 255.0f);
                                        }
                                    }
                                    break;

                                case VertexElementUsage.RegionIds:
                                    {
                                        FbxLayerElementVertexColor layerColor = fmesh.GetElementVertexColor("RegionIds");
                                        if (layerColor != null)
                                        {
                                            int mappingIndex = (layerColor.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (i * 3) + j;
                                            int actualIndex = mappingIndex;
                                            if (layerColor.ReferenceMode != EReferenceMode.eDirect)
                                            {
                                                layerColor.IndexArray.GetAt(mappingIndex, out actualIndex);
                                            }

                                            layerColor.DirectArray.GetAt(actualIndex, out ColorBgra color);
                                            vertex.SetValue("RegionIds", (int)color.R);
                                        }
                                    }
                                    break;

                                case VertexElementUsage.SubMaterialIndex:
                                    {
                                        FbxLayerElementVertexColor layerColor = fmesh.GetElementVertexColor("SubMaterialIndex");
                                        if (layerColor != null)
                                        {
                                            int mappingIndex = (layerColor.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (i * 3) + j;
                                            int actualIndex = mappingIndex;
                                            if (layerColor.ReferenceMode != EReferenceMode.eDirect)
                                            {
                                                layerColor.IndexArray.GetAt(mappingIndex, out actualIndex);
                                            }

                                            layerColor.DirectArray.GetAt(actualIndex, out ColorBgra color);
                                            vertex.SetValue("SubMaterialIndex", color);
                                        }
                                    }
                                    break;

                                case VertexElementUsage.Pos:
                                case VertexElementUsage.BinormalSign:
                                case VertexElementUsage.Binormal:
                                case VertexElementUsage.Normal:
                                case VertexElementUsage.Tangent:
                                case VertexElementUsage.TangentSpace:
                                case VertexElementUsage.TexCoord0:
                                case VertexElementUsage.RadiosityTexCoord:
                                case VertexElementUsage.DisplacementMapTexCoord:
                                case VertexElementUsage.BoneIndices2:
                                case VertexElementUsage.BoneWeights2:
                                case VertexElementUsage.Unknown:
                                    break;

                                default:
                                    {
                                        if (elem.Usage >= VertexElementUsage.TexCoord1 && elem.Usage <= VertexElementUsage.TexCoord7)
                                        {
                                            int uvIndex = (int)(elem.Usage - VertexElementUsage.TexCoord0);
                                            FbxLayerElementUV layerUV = fmesh.GetElementUV(uvIndex, FbxLayerElement.EType.eUnknown);
                                            if (layerUV != null)
                                            {
                                                int mappingIndex = (layerUV.MappingMode == EMappingMode.eByControlPoint) ? vertexIndex : (i * 3) + j;
                                                int actualIndex = mappingIndex;
                                                if (layerUV.ReferenceMode != EReferenceMode.eDirect)
                                                {
                                                    layerUV.IndexArray.GetAt(mappingIndex, out actualIndex);
                                                }

                                                layerUV.DirectArray.GetAt(actualIndex, out Vector2 uv);
                                                vertex.SetValue("TexCoord" + uvIndex, uv);
                                            }
                                        }
                                        else
                                        {
                                            throw new FBXImportUnimplementDataTypeException(elem.Usage);
                                        }
                                    }
                                    break;
                            }
                        }

                        int foundIdx = -1;
                        if (indexToVertexMap[vertexIndex] != null)
                        {
                            foreach (int idx in indexToVertexMap[vertexIndex])
                            {
                                if (vertices[idx].GetValue<Vector4>("Pos") != vertex.GetValue<Vector4>("Pos"))
                                {
                                    continue;
                                }

                                if (vertices[idx].GetValue<Vector3>("Normal") != vertex.GetValue<Vector3>("Normal"))
                                {
                                    continue;
                                }

                                if (vertices[idx].GetValue<Vector3>("Tangent") != vertex.GetValue<Vector3>("Tangent"))
                                {
                                    continue;
                                }

                                if (vertices[idx].GetValue<Vector3>("Binormal") != vertex.GetValue<Vector3>("Binormal"))
                                {
                                    continue;
                                }

                                for (int k = 0; k < 8; k++)
                                {
                                    string channelName = "TexCoord" + k;
                                    if (vertex.HasValue(channelName))
                                    {
                                        if (vertices[idx].GetValue<Vector2>(channelName) != vertex.GetValue<Vector2>(channelName))
                                        {
                                            foundIdx = -2;
                                            break;
                                        }

                                    }
                                }

                                if (foundIdx == -1)
                                {
                                    foundIdx = idx;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            indexToVertexMap[vertexIndex] = new List<int>();
                        }

                        if (foundIdx < 0)
                        {
                            if (vertices[vertexIndex] == null)
                            {
                                vertices[vertexIndex] = vertex;
                                indexToVertexMap[vertexIndex].Add(vertexIndex);
                                indices.Add(vertexIndex);
                            }
                            else
                            {
                                vertices.Add(vertex);
                                indexToVertexMap[vertexIndex].Add(vertices.Count - 1);
                                indices.Add(vertices.Count - 1);
                            }
                        }
                        else
                        {
                            indices.Add(foundIdx);
                        }
                    }
                }

                //if (foundBoneInfluences > totalBoneInfluences)
                //{
                //    // display warning about mismatching bones per vertex
                //    logger.LogWarning("Imported section '" + sectionNode.Name + "' contains " + foundBoneInfluences + " bones per vertex when the maximum for this section is " + totalBoneInfluences + " bones per vertex. Extra bone influences have been removed. This may result in incorrect skinning");
                //}

                // find and remove any redundant vertices
                List<int> indexToIndexMap = new List<int>(new int[vertices.Count]);
                int actualVertexId = 0;

                for (int vertexId = 0; vertexId < vertices.Count; vertexId++, actualVertexId++)
                {
                    if (vertices[vertexId] == null)
                    {
                        vertices.RemoveAt(vertexId);
                        vertexId--;
                    }
                    else
                    {
                        indexToIndexMap[actualVertexId] = vertexId;
                    }
                }

                // write new vertices
                using (NativeWriter chunkWriter = new NativeWriter(verticesBuffer, true))
                {
                    chunkWriter.Position = chunkWriter.Length;

                    for (int i = 0; i < meshSection.GeometryDeclDesc[0].Streams.Length; i++)
                    {
                        GeometryDeclarationDesc.Stream stream = meshSection.GeometryDeclDesc[0].Streams[i];
                        if (stream.VertexStride == 0)
                        {
                            continue;
                        }

                        foreach (DbObject vertex in vertices)
                        {
                            Vector4 tmp = vertex.GetValue<Vector4>("Pos");
                            Vector3 position = Vector3.Transform(new Vector3(tmp.X, tmp.Y, tmp.Z), sectionMatrix);

                            Vector3 normal = Vector3.TransformNormal(vertex.GetValue<Vector3>("Normal"), sectionMatrix);
                            Vector3 tangent = Vector3.TransformNormal(vertex.GetValue<Vector3>("Tangent"), sectionMatrix);
                            Vector3 binormal = Vector3.TransformNormal(vertex.GetValue<Vector3>("Binormal"), sectionMatrix);

                            // for some reason the tangent gets stored inverted
                            tangent *= -1.0f;

                            ushort[] finalBoneIndices = vertex.GetValue<ushort[]>("BoneIndices");
                            byte[] finalBoneWeights = vertex.GetValue<byte[]>("BoneWeights");
                            
                            // for some reason some rigid meshes have bone indices and weights
                            // so we just make them all 0
                            if (finalBoneIndices == null)
                            {
                                finalBoneIndices = new ushort[8];
                            }
                            if (finalBoneWeights == null)
                            {
                                finalBoneWeights = new byte[8];
                            }

                            int currentStride = 0;
                            foreach (GeometryDeclarationDesc.Element elem in meshSection.GeometryDeclDesc[0].Elements)
                            {
                                if (elem.Usage == VertexElementUsage.Unknown)
                                {
                                    continue;
                                }

                                if (elem.StreamIndex == i && currentStride < stream.VertexStride)
                                {
                                    switch (elem.Usage)
                                    {
                                        case VertexElementUsage.Pos:
                                            {
                                                if (elem.Format == VertexElementFormat.Float3 || elem.Format == VertexElementFormat.Float4)
                                                {
                                                    chunkWriter.Write(position.X);
                                                    chunkWriter.Write(position.Y);
                                                    chunkWriter.Write(position.Z);

                                                    if (elem.Format == VertexElementFormat.Float4)
                                                    {
                                                        chunkWriter.Write(1.0f);
                                                    }
                                                }
                                                else if (elem.Format == VertexElementFormat.Half3 || elem.Format == VertexElementFormat.Half4)
                                                {
                                                    chunkWriter.Write(HalfUtils.Pack(position.X));
                                                    chunkWriter.Write(HalfUtils.Pack(position.Y));
                                                    chunkWriter.Write(HalfUtils.Pack(position.Z));

                                                    if (elem.Format == VertexElementFormat.Half4)
                                                    {
                                                        chunkWriter.Write(HalfUtils.Pack(1.0f));
                                                    }
                                                }
                                            }
                                            break;

                                        case VertexElementUsage.BinormalSign:
                                            {
                                                if (elem.Format == VertexElementFormat.Half)
                                                {
                                                    chunkWriter.Write(HalfUtils.Pack((Vector3.Dot(binormal, Vector3.Cross(normal, tangent))) < 0.0f ? 1.0f : -1.0f));
                                                }
                                                else if (elem.Format == VertexElementFormat.Half4 || elem.Format == VertexElementFormat.Float4)
                                                {
                                                    if (elem.Format == VertexElementFormat.Half4)
                                                    {
                                                        chunkWriter.Write(HalfUtils.Pack(tangent.X));
                                                        chunkWriter.Write(HalfUtils.Pack(tangent.Y));
                                                        chunkWriter.Write(HalfUtils.Pack(tangent.Z));
                                                        chunkWriter.Write(HalfUtils.Pack((Vector3.Dot(binormal, Vector3.Cross(normal, tangent))) < 0.0f ? 1.0f : -1.0f));
                                                    }
                                                    else
                                                    {
                                                        chunkWriter.Write(tangent.X);
                                                        chunkWriter.Write(tangent.Y);
                                                        chunkWriter.Write(tangent.Z);
                                                        chunkWriter.Write((Vector3.Dot(binormal, Vector3.Cross(normal, tangent))) < 0.0f ? 1.0f : -1.0f);
                                                    }
                                                }
                                                else
                                                {
                                                    chunkWriter.Write((Vector3.Dot(binormal, Vector3.Cross(normal, tangent))) < 0.0f ? 1.0f : -1.0f);
                                                }
                                            }
                                            break;

                                        case VertexElementUsage.BoneIndices:
                                            {
                                                if (elem.Format == VertexElementFormat.UShort4)
                                                {
                                                    chunkWriter.Write(finalBoneIndices[4]);
                                                    chunkWriter.Write(finalBoneIndices[5]);
                                                    chunkWriter.Write(finalBoneIndices[6]);
                                                    chunkWriter.Write(finalBoneIndices[7]);
                                                }
                                                else
                                                {
                                                    chunkWriter.Write((byte)finalBoneIndices[4]);
                                                    chunkWriter.Write((byte)finalBoneIndices[5]);
                                                    chunkWriter.Write((byte)finalBoneIndices[6]);
                                                    chunkWriter.Write((byte)finalBoneIndices[7]);
                                                }
                                            }
                                            break;

                                        case VertexElementUsage.BoneWeights:
                                            {
                                                chunkWriter.Write(finalBoneWeights[4]);
                                                chunkWriter.Write(finalBoneWeights[5]);
                                                chunkWriter.Write(finalBoneWeights[6]);
                                                chunkWriter.Write(finalBoneWeights[7]);
                                            }
                                            break;

                                        case VertexElementUsage.BoneIndices2:
                                            {
                                                if (elem.Format == VertexElementFormat.UShort4)
                                                {
                                                    chunkWriter.Write(finalBoneIndices[0]);
                                                    chunkWriter.Write(finalBoneIndices[1]);
                                                    chunkWriter.Write(finalBoneIndices[2]);
                                                    chunkWriter.Write(finalBoneIndices[3]);
                                                }
                                                else
                                                {
                                                    chunkWriter.Write((byte)finalBoneIndices[0]);
                                                    chunkWriter.Write((byte)finalBoneIndices[1]);
                                                    chunkWriter.Write((byte)finalBoneIndices[2]);
                                                    chunkWriter.Write((byte)finalBoneIndices[3]);
                                                }
                                            }
                                            break;

                                        case VertexElementUsage.BoneWeights2:
                                            {
                                                chunkWriter.Write(finalBoneWeights[0]);
                                                chunkWriter.Write(finalBoneWeights[1]);
                                                chunkWriter.Write(finalBoneWeights[2]);
                                                chunkWriter.Write(finalBoneWeights[3]);
                                            }
                                            break;

                                        case VertexElementUsage.Binormal:
                                            {
                                                chunkWriter.Write(HalfUtils.Pack(binormal.X));
                                                chunkWriter.Write(HalfUtils.Pack(binormal.Y));
                                                chunkWriter.Write(HalfUtils.Pack(binormal.Z));
                                                chunkWriter.Write(HalfUtils.Pack(1.0f));
                                            }
                                            break;

                                        case VertexElementUsage.Normal:
                                            {
                                                chunkWriter.Write(HalfUtils.Pack(normal.X));
                                                chunkWriter.Write(HalfUtils.Pack(normal.Y));
                                                chunkWriter.Write(HalfUtils.Pack(normal.Z));
                                                chunkWriter.Write(HalfUtils.Pack(1.0f));
                                            }
                                            break;

                                        case VertexElementUsage.Tangent:
                                            {
                                                chunkWriter.Write(HalfUtils.Pack(tangent.X));
                                                chunkWriter.Write(HalfUtils.Pack(tangent.Y));
                                                chunkWriter.Write(HalfUtils.Pack(tangent.Z));
                                                chunkWriter.Write(HalfUtils.Pack(1.0f));
                                            }
                                            break;

                                        case VertexElementUsage.TangentSpace:
                                            {
                                                if (elem.Format == VertexElementFormat.UInt)
                                                {
                                                    // tangent space packed as a quaternion in a uint
                                                    uint ts = TangentSpaceCompression.PackQuaternion(tangent, binormal, normal);

                                                    chunkWriter.Write(ts);
                                                }
                                                else
                                                {
                                                    // axis angle normals (packed as either UByte4N or UShort4N)
                                                    Vector4 axisAngle = TangentSpaceCompression.PackAxisAngle(tangent, binormal, normal);

                                                    // convert to vertex element format
                                                    if (elem.Format == VertexElementFormat.UByte4N)
                                                    {
                                                        axisAngle[0] = Math.Clamp(axisAngle[0], 0f, 1f);
                                                        axisAngle[1] = Math.Clamp(axisAngle[1], 0f, 1f);
                                                        axisAngle[2] = Math.Clamp(axisAngle[2], 0f, 1f);
                                                        axisAngle[3] = Math.Clamp(axisAngle[3], 0f, 1f);

                                                        int iX = (int)(axisAngle.X * 255f + 0.5f);
                                                        int iY = (int)(axisAngle.Y * 255f + 0.5f);
                                                        int iZ = (int)(axisAngle.Z * 255f + 0.5f);
                                                        int iW = (int)(axisAngle.W * 255f + 0.5f);
                                                        chunkWriter.Write((iX & 0xFF) | ((iY & 0xFF) << 8) | ((iZ & 0xFF) << 16) | ((iW & 0xFF) << 24));
                                                    }
                                                    else if (elem.Format == VertexElementFormat.UShort4N)
                                                    {
                                                        chunkWriter.Write((ushort)Math.Round(Math.Clamp(axisAngle.X * 65535f, 0f, 65535f)));
                                                        chunkWriter.Write((ushort)Math.Round(Math.Clamp(axisAngle.Y * 65535f, 0f, 65535f)));
                                                        chunkWriter.Write((ushort)Math.Round(Math.Clamp(axisAngle.Z * 65535f, 0f, 65535f)));
                                                        chunkWriter.Write((ushort)Math.Round(Math.Clamp(axisAngle.W * 65535f, 0f, 65535f)));
                                                    }
                                                }
                                            }
                                            break;

                                        case VertexElementUsage.RadiosityTexCoord:
                                            {
                                                chunkWriter.Write(HalfUtils.Pack(0.0f));
                                                chunkWriter.Write(HalfUtils.Pack(0.0f));
                                            }
                                            break;

                                        case VertexElementUsage.Color0:
                                            {
                                                if (vertex.HasValue("Color0"))
                                                {
                                                    ColorBgra color = vertex.GetValue<ColorBgra>("Color0");
                                                    chunkWriter.Write(color.R);
                                                    chunkWriter.Write(color.G);
                                                    chunkWriter.Write(color.B);
                                                    chunkWriter.Write(color.A);
                                                }
                                                else
                                                {
                                                    chunkWriter.Write(0);
                                                }
                                            }
                                            break;

                                        case VertexElementUsage.Color1:
                                            {
                                                if (vertex.HasValue("Color1"))
                                                {
                                                    ColorBgra color = vertex.GetValue<ColorBgra>("Color0");
                                                    chunkWriter.Write(color.R);
                                                    chunkWriter.Write(color.G);
                                                    chunkWriter.Write(color.B);
                                                    chunkWriter.Write(color.A);
                                                }
                                                else
                                                {
                                                    chunkWriter.Write(0);
                                                }
                                            }
                                            break;

                                        case VertexElementUsage.MaskUv:
                                            {
                                                if (vertex.HasValue("MaskUv"))
                                                {
                                                    Vector2 uv = vertex.GetValue<Vector2>("MaskUv");
                                                    chunkWriter.Write((short)((uv.X * 2 - 1) * short.MaxValue));
                                                    chunkWriter.Write((short)((uv.Y * 2 - 1) * short.MaxValue));
                                                }
                                                else
                                                {
                                                    chunkWriter.Write((ushort)0);
                                                    chunkWriter.Write((ushort)0);
                                                }
                                            }
                                            break;

                                        case VertexElementUsage.Delta:
                                            {
                                                if (vertex.HasValue("Delta"))
                                                {
                                                    ColorBgra color = vertex.GetValue<ColorBgra>("Delta");
                                                    chunkWriter.Write(HalfUtils.Pack(color.R * 255.0f));
                                                    chunkWriter.Write(HalfUtils.Pack(color.G * 255.0f));
                                                    chunkWriter.Write(HalfUtils.Pack(color.B * 255.0f));
                                                    chunkWriter.Write(HalfUtils.Pack(color.A * 255.0f));
                                                }
                                                else
                                                {
                                                    chunkWriter.Write(HalfUtils.Pack(0));
                                                    chunkWriter.Write(HalfUtils.Pack(0));
                                                    chunkWriter.Write(HalfUtils.Pack(0));
                                                    chunkWriter.Write(HalfUtils.Pack(0));
                                                }
                                            }
                                            break;

                                        case VertexElementUsage.BlendWeights:
                                            {
                                                if (vertex.HasValue("BlendWeights"))
                                                {
                                                    float x = vertex.GetValue<float>("BlendWeights");
                                                    chunkWriter.Write(x);
                                                }
                                                else
                                                {
                                                    chunkWriter.Write(0.0f);
                                                }
                                            }
                                            break;

                                        case VertexElementUsage.RegionIds:
                                            {
                                                if (vertex.HasValue("RegionIds"))
                                                {
                                                    int x = vertex.GetValue<int>("RegionIds");
                                                    chunkWriter.Write(x);
                                                }
                                                else
                                                {
                                                    chunkWriter.Write(0);
                                                }
                                            }
                                            break;

                                        case VertexElementUsage.SubMaterialIndex:
                                            {
                                                if (vertex.HasValue("SubMaterialIndex"))
                                                {
                                                    ColorBgra subMaterialIndex = vertex.GetValue<ColorBgra>("SubMaterialIndex");
                                                    chunkWriter.Write(subMaterialIndex.R);
                                                    chunkWriter.Write(subMaterialIndex.G);
                                                    chunkWriter.Write(subMaterialIndex.B);
                                                    chunkWriter.Write(subMaterialIndex.A);
                                                }
                                                else
                                                {
                                                    chunkWriter.Write(0);
                                                }
                                            }
                                            break;

                                        case VertexElementUsage.Unknown:
                                            break;

                                        default:
                                            {
                                                if (elem.Usage >= VertexElementUsage.TexCoord0 && elem.Usage <= VertexElementUsage.TexCoord7)
                                                {
                                                    string channelName = "TexCoord" + (int)(elem.Usage - VertexElementUsage.TexCoord0);
                                                    if (vertex.HasValue(channelName))
                                                    {
                                                        Vector2 uv = vertex.GetValue<Vector2>(channelName);
                                                        if (elem.Format == VertexElementFormat.Float2)
                                                        {
                                                            chunkWriter.Write(uv.X);
                                                            chunkWriter.Write(1.0f - uv.Y);
                                                        }
                                                        else
                                                        {
                                                            chunkWriter.Write(HalfUtils.Pack(uv.X));
                                                            chunkWriter.Write(HalfUtils.Pack(1.0f - uv.Y));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (elem.Format == VertexElementFormat.Float2)
                                                        {
                                                            chunkWriter.Write((float)0);
                                                            chunkWriter.Write((float)0);
                                                        }
                                                        else
                                                        {
                                                            chunkWriter.Write((ushort)0);
                                                            chunkWriter.Write((ushort)0);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    throw new FBXImportUnimplementDataTypeException(elem.Usage);
                                                }
                                            }
                                            break;
                                    }

                                    currentStride += elem.Size;
                                }
                            }

                            // rivals pads the vertex stride
                            if (currentStride != stream.VertexStride)
                            {
                                chunkWriter.Position += stream.VertexStride - currentStride;
                            }
                        }
                    }

                    meshSection.VertexCount += (uint)vertices.Count;
                }

                // write indices
                int numIndices = 0;
                for (int i = 0; i < indices.Count; i++)
                {
                    indicesBuffer.Add((uint)(indexOffset + indexToIndexMap[indices[i]]));
                    numIndices++;
                }

                meshSection.PrimitiveCount += (uint)(numIndices / 3);

                startIndex += (uint)numIndices;
                indexOffset += (uint)vertices.Count;
            }
        }

#nullable enable
        #region Neighborville mesh import

        private static void ImportNeighborvilleFbx(string inPath, ResAssetEntry inResource, EbxAssetEntry inAsset,
            FrostyMeshImportSettings inSettings, FrostyTaskWindow? inTask)
        {
            inTask?.Update("Reading Neighborville FBX geometry", 0);
            MeshSetGeometry mesh = MeshSetGeometry.Read(ReadAsset(App.AssetManager.GetRes(inResource), inResource.Name),
                inResource.ModifiedEntry?.ResMeta ?? inResource.ResMeta, ProfileVersion.PlantsVsZombiesBattleforNeighborville);
            Dictionary<Guid, ChunkAssetEntry> chunks = new Dictionary<Guid, ChunkAssetEntry>();
            MeshSetGeometry.GeometryReplacement replacement;
            if (mesh.IsSkinned)
            {
                EbxAssetEntry? skeletonEntry = App.AssetManager.GetEbxEntry(inSettings.SkeletonAsset);
                if (skeletonEntry is not { Type: "SkeletonAsset" } ||
                    App.AssetManager.GetEbx(skeletonEntry)?.RootObject is not { } skeleton ||
                    skeleton.GetType().GetProperty("BoneNames")?.GetValue(skeleton) is not IList { Count: > 0 } names)
                {
                    throw new InvalidDataException("Select a skeleton for the skinned MeshSet.");
                }

                MeshSkeleton bones = new MeshSkeleton(names.Cast<object>().Select(name => name switch
                {
                    CString text => (string)text,
                    string text => text,
                    _ => throw new InvalidDataException("The selected skeleton contains an invalid bone name.")
                }));
                replacement = mesh.ImportSkinnedFbx(inPath, bones, CancellationToken.None, ReadChunk);
            }
            else if (mesh.CanImportComposite)
            {
                replacement = mesh.ImportCompositeFbx(inPath, CancellationToken.None, ReadChunk);
            }
            else
            {
                replacement = mesh.ImportRigidFbx(inPath, CancellationToken.None, ReadChunk);
            }

            inTask?.Update("Writing Neighborville MeshSet buffers", 90);
            List<(ChunkAssetEntry Entry, byte[] Bytes, Sha1 Hash, uint LogicalSize)> stagedChunks =
                new List<(ChunkAssetEntry Entry, byte[] Bytes, Sha1 Hash, uint LogicalSize)>(replacement.Chunks.Count);
            // Prepare every payload before changing the project so a failed import keeps existing edits.
            foreach ((Guid id, byte[] data) in replacement.Chunks)
            {
                byte[] bytes = Utils.CompressFile(data);
                stagedChunks.Add((chunks[id], bytes, Utils.GenerateSha1(bytes), checked((uint)data.Length)));
            }
            byte[] resourceBytes = Utils.CompressFile(replacement.Resource, resType: (ResourceType)inResource.ResType);
            Sha1 resourceHash = Utils.GenerateSha1(resourceBytes);

            foreach ((ChunkAssetEntry chunk, byte[] bytes, Sha1 hash, uint logicalSize) in stagedChunks)
            {
                ModifiedAssetEntry modified = chunk.ModifiedEntry ??= new ModifiedAssetEntry();
                modified.Data = bytes;
                modified.DataObject = null;
                modified.Sha1 = hash;
                modified.LogicalOffset = 0;
                modified.LogicalSize = logicalSize;
                modified.RangeStart = 0;
                modified.RangeEnd = 0;
                modified.FirstMip = -1;
                inResource.LinkAsset(chunk);
            }
            ModifiedAssetEntry resource = inResource.ModifiedEntry ??= new ModifiedAssetEntry();
            resource.Data = resourceBytes;
            resource.DataObject = null;
            resource.OriginalSize = replacement.Resource.Length;
            resource.ResMeta = replacement.Metadata;
            resource.Sha1 = resourceHash;
            inAsset.LinkAsset(inResource);
            foreach (var chunk in stagedChunks)
            {
                chunk.Entry.IsDirty = true;
            }
            inResource.IsDirty = true;
            inTask?.Update(progress: 100);

            byte[] ReadChunk(Guid inId)
            {
                ChunkAssetEntry chunk = App.AssetManager.GetChunkEntry(inId)
                    ?? throw new InvalidDataException($"MeshSet geometry CHUNK '{inId}' is unavailable.");
                chunks.TryAdd(inId, chunk);
                return ReadAsset(App.AssetManager.GetChunk(chunk), inId.ToString());
            }
        }

        private static byte[] ReadAsset(Stream? inStream, string inName)
        {
            if (inStream is null)
            {
                throw new InvalidDataException($"MeshSet input '{inName}' is unavailable.");
            }
            using (inStream)
            {
                if (inStream is MemoryStream memory && memory.Position == 0)
                {
                    return memory.ToArray();
                }

                using (MemoryStream buffer = new MemoryStream())
                {
                    inStream.CopyTo(buffer);
                    return buffer.ToArray();
                }
            }
        }

        #endregion
    }

    #region Neighborville FBX parsing

    internal static class MeshFbxImport
    {
        internal sealed record Section(int Lod, MeshGeometry.Section Geometry, Skin? Weights = null);

        private static readonly Regex s_lodSuffix = new(@"lod[\s_.-]*(\d+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        internal static IReadOnlyList<Section> ReadRigidSections(string inPath, CancellationToken inToken) =>
            ReadSections(inPath, null, inToken, false, null);

        internal static IReadOnlyList<Section> ReadSkinnedSections(string inPath, MeshSkeleton inSkeleton, CancellationToken inToken, bool inAllowProceduralBones = false) =>
            ReadSections(inPath, inSkeleton, inToken, inAllowProceduralBones, null);

        internal static IReadOnlyList<Section> ReadCompositeSections(string inPath, IReadOnlyList<Matrix4x4> inOriginalParts,
            out Matrix4x4[] outTransforms, CancellationToken inToken)
        {
            MeshSkeleton parts = MeshSkeleton.CreateComposite(inOriginalParts);
            outTransforms = new Matrix4x4[inOriginalParts.Count];
            return ReadSections(inPath, parts, inToken, false, outTransforms);
        }

        private static IReadOnlyList<Section> ReadSections(string inPath, MeshSkeleton? inSkeleton, CancellationToken inToken,
            bool inAllowProceduralBones, Matrix4x4[]? outCompositeTransforms)
        {
            Node document = MeshFbxDocument.Read(inPath, inToken);
            Node objects = RequireChild(document, "Objects");
            Node connections = RequireChild(document, "Connections");
            Dictionary<long, Node> models = objects.Children.Where(node => node.Name == "Model")
                .ToDictionary(node => RequireId(node, 0));
            Dictionary<long, Node> meshes = objects.Children.Where(node => node.Name == "Geometry" && node.Values.ElementAtOrDefault(2) is "Mesh")
                .ToDictionary(node => RequireId(node, 0));
            Dictionary<long, Node> deformers = objects.Children.Where(node => node.Name == "Deformer")
                .ToDictionary(node => RequireId(node, 0));
            ILookup<long, long> children = connections.Children.Where(node => node.Name == "C" && node.Values.FirstOrDefault() is "OO")
                .ToLookup(node => RequireId(node, 2), node => RequireId(node, 1));
            IReadOnlyDictionary<string, ushort>? boneIndices = inSkeleton is null ? null : IndexBones(inSkeleton);

            Dictionary<long, long> parents = new();
            foreach (IGrouping<long, long> group in children.Where(group => models.ContainsKey(group.Key)))
            {
                foreach (long child in group)
                {
                    if ((models.ContainsKey(child) || meshes.ContainsKey(child)) && !parents.TryAdd(child, group.Key) && parents[child] != group.Key)
                    {
                        throw new NotSupportedException("FBX objects connected to multiple models are unsupported.");
                    }
                }
            }

            if (outCompositeTransforms is not null)
            {
                ReadCompositeTransforms(models, parents, boneIndices!, outCompositeTransforms);
            }

            List<Section> sections = new();
            foreach ((long meshId, Node mesh) in meshes)
            {
                inToken.ThrowIfCancellationRequested();
                if (!parents.TryGetValue(meshId, out long model))
                {
                    continue;
                }

                string name = GetModelName(models[model]);
                int separator = name.IndexOf(':');
                int? lod = separator >= 0 ? ParseLod(name[(separator + 1)..]) : null;
                string sectionName = lod.HasValue ? name[..separator] : name;
                Matrix4x4 transform = Matrix4x4.Identity;
                HashSet<long> visited = new();
                for (long current = model; current != 0 && models.TryGetValue(current, out Node? node); current = parents.GetValueOrDefault(current))
                {
                    if (!visited.Add(current))
                    {
                        throw new InvalidDataException("The FBX model hierarchy contains a cycle.");
                    }
                    if (current != model)
                    {
                        lod ??= ParseLod(GetModelName(node));
                    }
                    transform *= ReadLocalTransform(node);
                }
                if (lod is { } level)
                {
                    long[] skins = children[meshId].Distinct().Where(id => deformers.GetValueOrDefault(id)?.Values.ElementAtOrDefault(2) is "Skin")
                        .ToArray();
                    if (skins.Length > 1)
                    {
                        throw new NotSupportedException("FBX geometry with multiple skin deformers is unsupported.");
                    }
                    if (skins.Length != 0 && boneIndices is null)
                    {
                        throw new NotSupportedException("FBX skin deformers require skinned mesh import.");
                    }
                    Dictionary<ushort, CompositeJoint>? compositeBind = outCompositeTransforms is null ? null : new();
                    Dictionary<int, Weight[]>? weights = skins.Length == 0 ? null
                        : ReadSkinWeights(skins[0], children, deformers, models, boneIndices!, inToken, inAllowProceduralBones, compositeBind);
                    Section imported = ReadMesh(mesh, sectionName, level, transform, weights, inToken);
                    if (compositeBind is not null)
                    {
                        imported = BindCompositeParts(imported, compositeBind);
                    }
                    sections.Add(imported);
                }
            }
            if (sections.Count == 0)
            {
                throw new InvalidDataException("No FBX meshes have a LOD group or a flat section:LOD name.");
            }
            return sections;
        }

        private static void ReadCompositeTransforms(IReadOnlyDictionary<long, Node> inModels, IReadOnlyDictionary<long, long> inParents,
            IReadOnlyDictionary<string, ushort> inParts, Matrix4x4[] outTransforms)
        {
            bool[] found = new bool[outTransforms.Length];
            foreach ((long id, Node model) in inModels)
            {
                if (!inParts.TryGetValue(GetModelName(model), out ushort part))
                {
                    continue;
                }
                if (found[part])
                {
                    throw new InvalidDataException($"The FBX contains more than one PART_{part} node.");
                }
                found[part] = true;

                Matrix4x4 transform = Matrix4x4.Identity;
                HashSet<long> visited = new();
                for (long current = id; current != 0 && inModels.TryGetValue(current, out Node? node); current = inParents.GetValueOrDefault(current))
                {
                    if (!visited.Add(current))
                    {
                        throw new InvalidDataException("The FBX part hierarchy contains a cycle.");
                    }
                    transform *= ReadLocalTransform(node);
                }
                outTransforms[part] = transform;
            }
            for (int part = 0; part < found.Length; part++)
            {
                if (!found[part])
                {
                    throw new InvalidDataException($"The FBX is missing composite node PART_{part}.");
                }
            }
        }

        private static Section BindCompositeParts(Section inSection, IReadOnlyDictionary<ushort, CompositeJoint> inJoints)
        {
            if (inSection.Weights is not { } weights)
            {
                throw new InvalidDataException($"The FBX section '{inSection.Geometry.Name}' requires composite part weights.");
            }

            MeshGeometry.Section geometry = inSection.Geometry;
            int[] parts = new int[weights.Vertices.Count];
            for (int vertex = 0; vertex < parts.Length; vertex++)
            {
                if (weights.Vertices[vertex] is not [Weight influence])
                {
                    throw new InvalidDataException($"Each FBX vertex in '{inSection.Geometry.Name}' must belong to exactly one composite part.");
                }
                parts[vertex] = influence.Bone;
                if (!inJoints.TryGetValue(influence.Bone, out CompositeJoint joint) || joint.InverseBind.IsIdentity)
                {
                    continue;
                }

                geometry.Positions[vertex] = Vector3.Transform(geometry.Positions[vertex], joint.InverseBind);
                if (geometry.Normals is { } normals)
                {
                    normals[vertex] = Vector3.TransformNormal(normals[vertex], joint.NormalTransform);
                }
                if (geometry.Tangents is { } tangents)
                {
                    tangents[vertex] = Vector3.TransformNormal(tangents[vertex], joint.InverseBind);
                }
                if (geometry.Bitangents is { } bitangents)
                {
                    bitangents[vertex] = Vector3.TransformNormal(bitangents[vertex], joint.InverseBind);
                }
            }
            return inSection with { Geometry = geometry with { CompositePartIndices = parts }, Weights = null };
        }

        private static Node RequireChild(Node inNode, string inName) =>
            inNode.Find(inName) ?? throw new InvalidDataException($"The FBX {inNode.Name} record requires {inName}.");

        private static long RequireId(Node inNode, int inIndex) =>
            inNode.Values.ElementAtOrDefault(inIndex) is long value ? value : throw new InvalidDataException("The FBX object ID is missing or invalid.");

        private static string GetModelName(Node inModel)
        {
            string name = inModel.Values.ElementAtOrDefault(1) as string ?? throw new InvalidDataException("The FBX model has no name.");
            int binaryType = name.IndexOf("\0\u0001", StringComparison.Ordinal);
            if (binaryType != -1)
            {
                return name[..binaryType];
            }
            return name.StartsWith("Model::", StringComparison.Ordinal) ? name[7..] : name;
        }

        private static int? ParseLod(string inName)
        {
            Match match = s_lodSuffix.Match(inName);
            return match.Success && int.TryParse(match.Groups[1].ValueSpan, NumberStyles.None, CultureInfo.InvariantCulture, out int lod)
                ? lod : null;
        }

        private static Matrix4x4 ReadLocalTransform(Node inModel)
        {
            Node? properties = inModel.Find("Properties70");
            Vector3 rotation = ReadPropertyVector(properties, "Lcl Rotation", Vector3.Zero);
            Vector3 preRotation = ReadPropertyVector(properties, "PreRotation", Vector3.Zero);
            Vector3 postRotation = ReadPropertyVector(properties, "PostRotation", Vector3.Zero);
            Vector3 translation = ReadPropertyVector(properties, "Lcl Translation", Vector3.Zero);
            Vector3 scaling = ReadPropertyVector(properties, "Lcl Scaling", Vector3.One);
            Vector3 rotationPivot = ReadPropertyVector(properties, "RotationPivot", Vector3.Zero);
            Vector3 rotationOffset = ReadPropertyVector(properties, "RotationOffset", Vector3.Zero);
            Vector3 scalingPivot = ReadPropertyVector(properties, "ScalingPivot", Vector3.Zero);
            Vector3 scalingOffset = ReadPropertyVector(properties, "ScalingOffset", Vector3.Zero);
            long order = FindProperty(properties, "RotationOrder")?.Values.ElementAtOrDefault(4) as long? ?? 0;
            Matrix4x4.Invert(ReadRotation(postRotation, 0), out Matrix4x4 inversePost);
            return Matrix4x4.CreateTranslation(-scalingPivot) * Matrix4x4.CreateScale(scaling)
                * Matrix4x4.CreateTranslation(scalingPivot + scalingOffset - rotationPivot) * inversePost
                * ReadRotation(rotation, order) * ReadRotation(preRotation, 0)
                * Matrix4x4.CreateTranslation(rotationPivot + rotationOffset + translation);
        }

        private static Node? FindProperty(Node? inProperties, string inName) =>
            inProperties?.Children.FirstOrDefault(node => node.Name == "P" && node.Values.FirstOrDefault() is string name && name == inName);

        private static Vector3 ReadPropertyVector(Node? inProperties, string inName, Vector3 inDefault)
        {
            if (FindProperty(inProperties, inName) is not { Values.Count: >= 7 } node)
            {
                return inDefault;
            }
            return new Vector3(ToFiniteFloat(node.Values[4]), ToFiniteFloat(node.Values[5]), ToFiniteFloat(node.Values[6]));
        }

        private static Matrix4x4 ReadRotation(Vector3 inDegrees, long inOrder)
        {
            Vector3 radians = inDegrees * (MathF.PI / 180);
            Matrix4x4 x = Matrix4x4.CreateRotationX(radians.X);
            Matrix4x4 y = Matrix4x4.CreateRotationY(radians.Y);
            Matrix4x4 z = Matrix4x4.CreateRotationZ(radians.Z);
            return inOrder switch
            {
                0 => x * y * z, 1 => x * z * y, 2 => y * z * x,
                3 => y * x * z, 4 => z * x * y, 5 => z * y * x,
                _ when inDegrees == Vector3.Zero => Matrix4x4.Identity,
                _ => throw new NotSupportedException($"FBX rotation order {inOrder} is unsupported.")
            };
        }

        private static float ToFiniteFloat(object inValue)
        {
            float value = inValue switch
            {
                long integer => integer,
                double number => (float)number,
                _ => throw new InvalidDataException("An FBX geometry component is missing or invalid.")
            };
            return float.IsFinite(value) ? value : throw new InvalidDataException("An FBX geometry component is non-finite.");
        }

        #region Geometry and FBX layers

        private readonly record struct Corner(int Point, int Index, int Polygon);

        private sealed record Layer(string Type, string Name, int TypedIndex, int Channel, int Width, string Mapping, int[]? Indices, double[] Data,
            bool IsNamedChannel)
        {
            internal int Resolve(Corner inCorner)
            {
                int index = Mapping switch
                {
                    "ByVertice" or "ByVertex" or "ByControlPoint" => inCorner.Point,
                    "ByPolygonVertex" => inCorner.Index,
                    "ByPolygon" => inCorner.Polygon,
                    "AllSame" => 0,
                    _ => throw new NotSupportedException($"FBX {Type} mapping {Mapping} is unsupported.")
                };
                if (Indices is not null)
                {
                    if ((uint)index >= (uint)Indices.Length)
                    {
                        throw new InvalidDataException($"FBX {Type} mapping is missing an index.");
                    }
                    index = Indices[index];
                }
                if (index < 0 || index >= Data.Length / Width)
                {
                    throw new InvalidDataException($"FBX {Type} refers to a value outside the layer.");
                }
                return index;
            }

            internal Vector4 Read(Corner inCorner)
            {
                int offset = Resolve(inCorner) * Width;
                return ReadVector(Data.AsSpan(offset, Width));
            }
        }

        private sealed class CornerComparer : IEqualityComparer<Corner>
        {
            private readonly IReadOnlyList<Layer> m_layers;

            internal CornerComparer(IReadOnlyList<Layer> inLayers)
            {
                m_layers = inLayers;
            }

            public bool Equals(Corner x, Corner y) =>
                x.Point == y.Point && m_layers.All(layer => layer.Resolve(x) == layer.Resolve(y));

            public int GetHashCode(Corner inCorner)
            {
                HashCode hash = new();
                hash.Add(inCorner.Point);
                foreach (Layer layer in m_layers)
                {
                    hash.Add(layer.Resolve(inCorner));
                }
                return hash.ToHashCode();
            }
        }

        private static Section ReadMesh(Node inMesh, string inName, int inLod, Matrix4x4 inTransform,
            IReadOnlyDictionary<int, Weight[]>? inWeights, CancellationToken inToken)
        {
            double[] points = ReadNumbers(RequireChild(inMesh, "Vertices"));
            int[] polygons = ReadIndices(RequireChild(inMesh, "PolygonVertexIndex"));
            if (points.Length == 0 || points.Length % 3 != 0 || polygons.Length == 0)
            {
                throw new InvalidDataException("The FBX geometry has invalid vertices or polygon indices.");
            }
            if (inWeights is not null && inWeights.Keys.Any(index => (uint)index >= (uint)(points.Length / 3)))
            {
                throw new InvalidDataException("An FBX skin cluster references a missing control point.");
            }
            if (!Matrix4x4.Invert(inTransform, out Matrix4x4 inverse))
            {
                throw new InvalidDataException("The FBX mesh transform is not invertible.");
            }
            Matrix4x4 normalTransform = Matrix4x4.Transpose(inverse);
            bool shouldFlipWinding = inTransform.GetDeterminant() < 0;
            Layer[] layers = ReadLayers(inMesh).ToArray();
            PreferPopulatedPrimaryUv(layers);
            AssignChannels(layers, "UV", inName);
            AssignChannels(layers, "Color", inName);
            Dictionary<Corner, int> expanded = new(new CornerComparer(layers));
            List<Corner> corners = new();
            List<int> indices = new();
            List<int> face = new(4);
            int polygon = 0;
            for (int index = 0; index < polygons.Length; index++)
            {
                if ((index & 4095) == 0)
                {
                    inToken.ThrowIfCancellationRequested();
                }
                int value = polygons[index];
                int point = value < 0 ? ~value : value;
                if ((uint)point >= (uint)(points.Length / 3))
                {
                    throw new InvalidDataException("An FBX polygon references a missing control point.");
                }
                Corner corner = new(point, index, polygon);
                if (!expanded.TryGetValue(corner, out int vertex))
                {
                    vertex = corners.Count;
                    corners.Add(corner);
                    expanded.Add(corner, vertex);
                }
                face.Add(vertex);
                if (value < 0)
                {
                    AppendPolygon(points, corners, face, shouldFlipWinding, indices, inToken);
                    face.Clear();
                    polygon++;
                }
            }
            if (face.Count != 0)
            {
                throw new InvalidDataException("The FBX polygon list ends without a polygon terminator.");
            }

            MeshGeometry.Section section = new(0, inName, 0, MeshSubsetCategoryFlags.MeshSubsetCategoryFlags_Opaque, corners.Select(corner =>
                Vector3.Transform(ToVector3(ReadVector(points.AsSpan(corner.Point * 3, 3))), inTransform)).ToArray(), indices.ToArray());
            Vector3[]? normals = ReadDirections(layers, "Normal", corners, normalTransform);
            Vector3[]? tangents = ReadDirections(layers, "Tangent", corners, inTransform);
            Vector3[]? bitangents = ReadDirections(layers, "Binormal", corners, inTransform);
            var uvs = layers.Where(layer => layer.Type == "UV").ToDictionary(layer => layer.Channel, layer => corners.Select(corner =>
            {
                Vector4 value = layer.Read(corner);
                return new Vector2(value.X, 1 - value.Y);
            }).ToArray());
            var colors = layers.Where(layer => layer.Type == "Color").ToDictionary(layer => layer.Channel,
                layer => corners.Select(layer.Read).ToArray());
            inToken.ThrowIfCancellationRequested();
            MeshGeometry.Section geometry = section with
            {
                Normals = normals,
                Tangents = tangents,
                Bitangents = bitangents,
                TextureCoordinates = uvs,
                RadiosityCoordinates = ReadRadiosityLayers(layers, corners),
                VertexColors = colors
            };
            Skin? skin = inWeights is null ? null : new Skin(corners.Select(corner => inWeights.GetValueOrDefault(corner.Point) ?? []).ToArray());
            return new Section(inLod, geometry, skin);
        }

        private static MeshGeometry.RadiosityCoordinate[]? ReadRadiosityLayers(IReadOnlyList<Layer> inLayers, IReadOnlyList<Corner> inCorners)
        {
            Layer[] coordinates = inLayers.Where(layer => layer.Type == "RadiosityTexCoord").ToArray();
            Layer[] charts = inLayers.Where(layer => layer.Type == "RadiosityChartId").ToArray();
            if (coordinates.Length == 0 && charts.Length == 0)
            {
                return null;
            }
            if (coordinates.Length != 1 || charts.Length != 1)
            {
                throw new InvalidDataException("FBX baked radiosity requires one RadiosityTexCoord and one RadiosityChartId layer.");
            }

            MeshGeometry.RadiosityCoordinate[] result = new MeshGeometry.RadiosityCoordinate[inCorners.Count];
            for (int index = 0; index < result.Length; index++)
            {
                Corner corner = inCorners[index];
                Vector4 uv = coordinates[0].Read(corner);
                Layer chart = charts[0];
                int offset = chart.Resolve(corner) * chart.Width;
                double high = chart.Data[offset];
                double low = chart.Data[offset + 1];
                if (!(high >= 0 && high <= ushort.MaxValue && low >= 0 && low <= ushort.MaxValue)
                    || high != Math.Truncate(high) || low != Math.Truncate(low))
                {
                    throw new InvalidDataException("An FBX radiosity chart ID must contain two unsigned 16-bit integers.");
                }
                result[index] = new MeshGeometry.RadiosityCoordinate(new Vector2(uv.X, uv.Y), ((uint)high << 16) | (uint)low);
            }
            return result;
        }

        private static Vector3[]? ReadDirections(IEnumerable<Layer> inLayers, string inType, IEnumerable<Corner> inCorners, Matrix4x4 inTransform)
        {
            Layer? layer = inLayers.FirstOrDefault(layer => layer.Type == inType);
            return layer is null ? null : inCorners.Select(corner =>
            {
                Vector3 value = ToVector3(layer.Read(corner));
                if (inTransform.IsIdentity)
                {
                    return value;
                }
                value = Vector3.TransformNormal(value, inTransform);
                return value.LengthSquared() > 0 ? Vector3.Normalize(value) : Vector3.Zero;
            }).ToArray();
        }

        private static IEnumerable<Layer> ReadLayers(Node inMesh)
        {
            foreach (Node node in inMesh.Children)
            {
                (string type, string dataName, int width) = node.Name switch
                {
                    "LayerElementNormal" => ("Normal", "Normals", 3),
                    "LayerElementTangent" => ("Tangent", "Tangents", 3),
                    "LayerElementBinormal" => ("Binormal", "Binormals", 3),
                    "LayerElementUV" => ("UV", "UV", 2),
                    "LayerElementColor" => ("Color", "Colors", 4),
                    _ => (string.Empty, string.Empty, 0)
                };
                if (width == 0)
                {
                    continue;
                }
                Node? values = node.Find(dataName);
                Node? indexValues = node.Find(dataName + "Index") ?? node.Find(type + "Index");
                // Frosty's FBX exporter can emit a tangent layer with no samples.
                if (values is null && indexValues is null && type is ("Tangent" or "Binormal"))
                {
                    continue;
                }

                string reference = RequireChild(node, "ReferenceInformationType").Values.FirstOrDefault() as string ?? string.Empty;
                int[]? indices = reference switch
                {
                    "Direct" => null,
                    "Index" or "IndexToDirect" => ReadIndices(indexValues ?? RequireChild(node, type + "Index")),
                    _ => throw new NotSupportedException($"FBX {type} reference {reference} is unsupported.")
                };
                string mapping = RequireChild(node, "MappingInformationType").Values.FirstOrDefault() as string ?? string.Empty;
                double[] data = ReadNumbers(values ?? RequireChild(node, dataName));
                if (data.Length % width != 0)
                {
                    throw new InvalidDataException($"The FBX {type} layer has an invalid element count.");
                }
                int typedIndex = checked((int)RequireId(node, 0));
                int channel = typedIndex;
                string name = node.Find("Name")?.Values.FirstOrDefault() as string ?? string.Empty;
                if (type == "UV" && name is ("RadiosityTexCoord" or "RadiosityChartId"))
                {
                    type = name;
                }
                bool isNamedChannel = false;
                if (type == "UV" && name.StartsWith("UVChannel", StringComparison.OrdinalIgnoreCase)
                    && int.TryParse(name.AsSpan(9), NumberStyles.None, CultureInfo.InvariantCulture, out int explicitChannel))
                {
                    channel = explicitChannel;
                    isNamedChannel = true;
                }
                if (type == "Color" && name.StartsWith("VColor", StringComparison.OrdinalIgnoreCase)
                    && int.TryParse(name.AsSpan(6), NumberStyles.None, CultureInfo.InvariantCulture, out explicitChannel) && explicitChannel > 0)
                {
                    channel = explicitChannel - 1;
                    isNamedChannel = true;
                }
                yield return new Layer(type, name, typedIndex, channel, width, mapping, indices, data, isNamedChannel);
            }
        }

        private static void PreferPopulatedPrimaryUv(Layer[] ioLayers)
        {
            int primary = Array.FindIndex(ioLayers, layer => layer.Type == "UV" && layer.Channel == 0
                && !layer.IsNamedChannel && layer.Name == "UVMap");
            int named = Array.FindIndex(ioLayers, layer => layer.Type == "UV" && layer.Channel == 0 && layer.IsNamedChannel);
            if (primary < 0 || named < 0)
            {
                return;
            }

            // A UVMap prepended in Blender moves the numbered layers one slot later in the FBX.
            bool hasPrependedMap = ioLayers.Where(layer => layer.Type == "UV" && layer.IsNamedChannel)
                .All(layer => layer.TypedIndex > 0 && layer.TypedIndex - 1 == layer.Channel);
            if (!hasPrependedMap && (ioLayers[named].Data.Length == 0 || ioLayers[named].Data.Any(value => value != 0)))
            {
                return;
            }

            // Blender can retain an empty Frosty layer alongside the populated primary map.
            Layer uvMap = ioLayers[primary];
            if (uvMap.Mapping == "AllSame" || uvMap.Data.Length < 4)
            {
                return;
            }
            int first = (uvMap.Indices?.FirstOrDefault() ?? 0) * 2;
            int valueCount = uvMap.Indices?.Length ?? uvMap.Data.Length / 2;
            for (int index = 1; index < valueCount; index++)
            {
                int value = (uvMap.Indices?[index] ?? index) * 2;
                if ((uint)first < (uint)(uvMap.Data.Length - 1) && (uint)value < (uint)(uvMap.Data.Length - 1)
                    && (uvMap.Data[first] != uvMap.Data[value] || uvMap.Data[first + 1] != uvMap.Data[value + 1]))
                {
                    ioLayers[primary] = uvMap with { IsNamedChannel = true };
                    if (hasPrependedMap)
                    {
                        for (int layerIndex = 0; layerIndex < ioLayers.Length; layerIndex++)
                        {
                            Layer layer = ioLayers[layerIndex];
                            if (layer.Type == "UV" && layer.IsNamedChannel)
                            {
                                ioLayers[layerIndex] = layer with { Channel = layer.TypedIndex };
                            }
                        }
                    }
                    else
                    {
                        ioLayers[named] = ioLayers[named] with { IsNamedChannel = false };
                    }
                    return;
                }
            }
        }

        private static void AssignChannels(Layer[] ioLayers, string inType, string inMeshName)
        {
            HashSet<int> used = new();
            foreach (Layer layer in ioLayers)
            {
                if (layer.Type == inType && layer.IsNamedChannel && !used.Add(layer.Channel))
                {
                    throw new InvalidDataException($"FBX mesh '{inMeshName}' names more than one {inType} layer for channel {layer.Channel}.");
                }
            }

            // Reserve free typed indices before moving layers that collide with a named channel.
            List<int> collisions = new();
            for (int index = 0; index < ioLayers.Length; index++)
            {
                Layer layer = ioLayers[index];
                if (layer.Type == inType && !layer.IsNamedChannel && !used.Add(layer.Channel))
                {
                    collisions.Add(index);
                }
            }
            int next = 0;
            foreach (int index in collisions)
            {
                while (!used.Add(next))
                {
                    next++;
                }
                ioLayers[index] = ioLayers[index] with { Channel = next };
                next++;
            }
        }

        private static double[] ReadNumbers(Node inNode) => inNode.Values.FirstOrDefault() switch
        {
            double[] values => values,
            float[] values => Array.ConvertAll(values, value => (double)value),
            _ => throw new InvalidDataException($"The FBX {inNode.Name} array is missing or invalid.")
        };

        private static int[] ReadIndices(Node inNode) => inNode.Values.FirstOrDefault() switch
        {
            int[] values => values,
            long[] values => Array.ConvertAll(values, value => checked((int)value)),
            double[] values => Array.ConvertAll(values, value => value == Math.Truncate(value) ? checked((int)value)
                : throw new InvalidDataException("An FBX index is not an integer.")),
            _ => throw new InvalidDataException($"The FBX {inNode.Name} index array is missing or invalid.")
        };

        private static Vector4 ReadVector(ReadOnlySpan<double> inData)
        {
            Vector4 result = Vector4.Zero;
            for (int index = 0; index < inData.Length; index++)
            {
                if (!float.IsFinite((float)inData[index]))
                {
                    throw new InvalidDataException("An FBX geometry component is non-finite.");
                }
                result[index] = (float)inData[index];
            }
            return result;
        }

        private static Vector3 ToVector3(Vector4 inValue) => new(inValue.X, inValue.Y, inValue.Z);

        #endregion

        #region Skin weights

        internal readonly record struct Weight(ushort Bone, double Value);
        private readonly record struct CompositeJoint(Matrix4x4 InverseBind, Matrix4x4 NormalTransform);

        internal sealed record Skin(IReadOnlyList<Weight[]> Vertices)
        {
            internal MeshGeometry.SkinBinding BuildBinding(int inSlotsPerVertex, int inMaxInfluences, CancellationToken inToken)
            {
                if (inSlotsPerVertex is not (4 or 8) || inMaxInfluences < 1 || inMaxInfluences > inSlotsPerVertex)
                {
                    throw new InvalidDataException("The MeshSet bone influence layout is invalid.");
                }
                MeshGeometry.BoneInfluence[] influences = new MeshGeometry.BoneInfluence[checked(Vertices.Count * inSlotsPerVertex)];
                SortedSet<ushort> bones = new();
                Span<int> quantized = stackalloc int[inMaxInfluences];
                Span<MeshGeometry.BoneInfluence> ordered = stackalloc MeshGeometry.BoneInfluence[inMaxInfluences];
                for (int vertex = 0; vertex < Vertices.Count; vertex++)
                {
                    if ((vertex & 4095) == 0)
                    {
                        inToken.ThrowIfCancellationRequested();
                    }
                    Weight[] weights = Vertices[vertex];
                    int count = Math.Min(weights.Length, inMaxInfluences);
                    if (count == 0)
                    {
                        continue;
                    }
                    double strongest = weights[0].Value;
                    double total = 0;
                    for (int index = 0; index < count; index++)
                    {
                        total += weights[index].Value / strongest;
                    }
                    int sum = 0;
                    for (int index = 0; index < count; index++)
                    {
                        quantized[index] = (int)Math.Round(weights[index].Value / strongest / total * byte.MaxValue);
                        sum += quantized[index];
                    }
                    quantized[0] += byte.MaxValue - sum;

                    int used = 0;
                    for (int index = 0; index < count; index++)
                    {
                        if (quantized[index] != 0)
                        {
                            ushort bone = weights[index].Bone;
                            bones.Add(bone);
                            ordered[used++] = new MeshGeometry.BoneInfluence(bone, (byte)quantized[index]);
                        }
                    }
                    ordered[..used].Sort(static (a, b) => a.PaletteIndex.CompareTo(b.PaletteIndex));
                    for (int index = 0; index < used; index++)
                    {
                        // the primary declaration holds the last four lanes
                        int lane = (inSlotsPerVertex - used + index + 4) % inSlotsPerVertex;
                        influences[vertex * inSlotsPerVertex + lane] = ordered[index];
                    }
                }

                ushort[] palette = bones.ToArray();
                for (int index = 0; index < influences.Length; index++)
                {
                    if ((index & 4095) == 0)
                    {
                        inToken.ThrowIfCancellationRequested();
                    }
                    MeshGeometry.BoneInfluence influence = influences[index];
                    if (influence.Weight != 0)
                    {
                        influences[index] = influence with { PaletteIndex = (ushort)Array.BinarySearch(palette, influence.PaletteIndex) };
                    }
                }
                return new MeshGeometry.SkinBinding(palette, influences, inSlotsPerVertex);
            }
        }

        private static IReadOnlyDictionary<string, ushort> IndexBones(MeshSkeleton inSkeleton)
        {
            Dictionary<string, ushort> indices = new(StringComparer.Ordinal);
            for (int index = 0; index < inSkeleton.Bones.Count; index++)
            {
                string name = inSkeleton.Bones[index].Name;
                if (index > ushort.MaxValue || !indices.TryAdd(name, (ushort)index))
                {
                    throw new InvalidDataException($"The selected skeleton has an invalid or ambiguous bone '{name}'.");
                }
            }
            return indices;
        }

        private static Dictionary<int, Weight[]> ReadSkinWeights(long inSkin, ILookup<long, long> inChildren,
            IReadOnlyDictionary<long, Node> inDeformers, IReadOnlyDictionary<long, Node> inModels,
            IReadOnlyDictionary<string, ushort> inBones, CancellationToken inToken, bool inAllowProceduralBones,
            Dictionary<ushort, CompositeJoint>? outCompositeBind = null)
        {
            Dictionary<int, Dictionary<ushort, double>> combined = new();
            foreach (long id in inChildren[inSkin].Distinct())
            {
                inToken.ThrowIfCancellationRequested();
                if (!inDeformers.TryGetValue(id, out Node? cluster) || cluster.Values.ElementAtOrDefault(2) is not "Cluster")
                {
                    continue;
                }
                Node? pointNode = cluster.Find("Indexes");
                Node? weightNode = cluster.Find("Weights");
                if (pointNode is null && weightNode is null)
                {
                    continue;
                }
                int[] indices = ReadIndices(pointNode ?? throw new InvalidDataException("The FBX skin cluster is missing its point indices."));
                double[] weights = ReadNumbers(weightNode ?? throw new InvalidDataException("The FBX skin cluster is missing its weights."));
                if (indices.Length != weights.Length)
                {
                    throw new InvalidDataException("The FBX skin cluster has mismatched indices and weights.");
                }
                if (cluster.Find("Mode")?.Values.FirstOrDefault() is "Additive")
                {
                    throw new NotSupportedException("FBX additive skin clusters are unsupported.");
                }

                ushort? bone = null;
                for (int index = 0; index < indices.Length; index++)
                {
                    if ((index & 4095) == 0)
                    {
                        inToken.ThrowIfCancellationRequested();
                    }
                    double weight = weights[index];
                    if (!double.IsFinite(weight) || weight < 0 || indices[index] < 0)
                    {
                        throw new InvalidDataException("The FBX skin cluster has an invalid point index or weight.");
                    }
                    if (weight == 0)
                    {
                        continue;
                    }
                    if (!bone.HasValue)
                    {
                        bone = ResolveBone(id, inChildren, inModels, inBones, inAllowProceduralBones);
                        if (outCompositeBind is not null)
                        {
                            CompositeJoint joint = ReadCompositeBind(cluster);
                            if (!outCompositeBind.TryAdd(bone.Value, joint) && outCompositeBind[bone.Value] != joint)
                            {
                                throw new InvalidDataException("The FBX composite part has conflicting bind transforms within one section.");
                            }
                        }
                    }
                    if (!combined.TryGetValue(indices[index], out Dictionary<ushort, double>? point))
                    {
                        point = new Dictionary<ushort, double>();
                        combined.Add(indices[index], point);
                    }
                    double sum = point.GetValueOrDefault(bone.Value) + weight;
                    if (!double.IsFinite(sum))
                    {
                        throw new InvalidDataException("The FBX skin weights exceed the supported range.");
                    }
                    point[bone.Value] = sum;
                }
            }

            Dictionary<int, Weight[]> result = new(combined.Count);
            foreach ((int point, Dictionary<ushort, double> weights) in combined)
            {
                inToken.ThrowIfCancellationRequested();
                result.Add(point, weights.OrderByDescending(pair => pair.Value).ThenBy(pair => pair.Key)
                    .Select(pair => new Weight(pair.Key, pair.Value)).ToArray());
            }
            return result;
        }

        private static CompositeJoint ReadCompositeBind(Node inCluster)
        {
            if (inCluster.Find("TransformLink") is not { } node)
            {
                return new CompositeJoint(Matrix4x4.Identity, Matrix4x4.Identity);
            }
            double[] values = ReadNumbers(node);
            if (values.Length != 16)
            {
                throw new InvalidDataException("The FBX composite part has an invalid bind transform.");
            }
            Matrix4x4 matrix = new(ToFiniteFloat(values[0]), ToFiniteFloat(values[1]), ToFiniteFloat(values[2]), ToFiniteFloat(values[3]),
                ToFiniteFloat(values[4]), ToFiniteFloat(values[5]), ToFiniteFloat(values[6]), ToFiniteFloat(values[7]),
                ToFiniteFloat(values[8]), ToFiniteFloat(values[9]), ToFiniteFloat(values[10]), ToFiniteFloat(values[11]),
                ToFiniteFloat(values[12]), ToFiniteFloat(values[13]), ToFiniteFloat(values[14]), ToFiniteFloat(values[15]));
            if (!Matrix4x4.Invert(matrix, out Matrix4x4 inverse))
            {
                throw new InvalidDataException("The FBX composite part has a noninvertible bind transform.");
            }
            return new CompositeJoint(inverse, Matrix4x4.Transpose(matrix));
        }

        private static ushort ResolveBone(long inCluster, ILookup<long, long> inChildren, IReadOnlyDictionary<long, Node> inModels,
            IReadOnlyDictionary<string, ushort> inBones, bool inAllowProceduralBones)
        {
            long[] links = inChildren[inCluster].Distinct().Where(inModels.ContainsKey).ToArray();
            if (links.Length != 1)
            {
                throw new InvalidDataException("A weighted FBX cluster requires one linked bone model.");
            }
            string name = GetModelName(inModels[links[0]]);
            if (inBones.TryGetValue(name, out ushort bone))
            {
                return bone;
            }
            const string c_proceduralBonePrefix = "PROC_Bone";
            if (inAllowProceduralBones && name.StartsWith(c_proceduralBonePrefix, StringComparison.Ordinal)
                && ushort.TryParse(name.AsSpan(c_proceduralBonePrefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out ushort procedural)
                && procedural < 0x8000)
            {
                return (ushort)(procedural | 0x8000);
            }
            throw new InvalidDataException($"The selected skeleton has no bone named '{name}'.");
        }

        #endregion

        #region Polygon triangulation

        private readonly record struct PolygonPoint(double X, double Y);

        private static void AppendPolygon(double[] inPoints, IReadOnlyList<Corner> inCorners, IReadOnlyList<int> inFace,
            bool inShouldFlipWinding, List<int> ioIndices, CancellationToken inToken)
        {
            if (inFace.Count < 3)
            {
                throw new InvalidDataException("An FBX polygon has fewer than three corners.");
            }
            if (inFace.Count == 3)
            {
                AppendTriangle(inFace[0], inFace[1], inFace[2], inShouldFlipWinding, ioIndices);
                return;
            }

            PolygonPoint[] projected = ProjectPolygon(inPoints, inCorners, inFace, inToken, out double orientation);
            ValidateBoundary(projected, inToken);
            List<int> remaining = new(projected.Length);
            for (int index = 0; index < projected.Length; index++)
            {
                remaining.Add(index);
            }

            int center = 1;
            int tested = 0;
            while (remaining.Count > 3)
            {
                inToken.ThrowIfCancellationRequested();
                int previous = remaining[(center + remaining.Count - 1) % remaining.Count];
                int current = remaining[center];
                int next = remaining[(center + 1) % remaining.Count];
                if (IsEar(projected, remaining, previous, current, next, orientation, inToken))
                {
                    AppendTriangle(inFace[previous], inFace[current], inFace[next], inShouldFlipWinding, ioIndices);
                    remaining.RemoveAt(center);
                    tested = 0;
                }
                else
                {
                    center++;
                    if (++tested == remaining.Count)
                    {
                        throw new InvalidDataException("An FBX polygon could not be triangulated.");
                    }
                }
                center %= remaining.Count;
            }
            if (Cross(projected[remaining[0]], projected[remaining[1]], projected[remaining[2]]) * orientation <= 0)
            {
                throw new InvalidDataException("An FBX polygon has a degenerate triangulation.");
            }
            AppendTriangle(inFace[remaining[0]], inFace[remaining[1]], inFace[remaining[2]], inShouldFlipWinding, ioIndices);
        }

        private static PolygonPoint[] ProjectPolygon(double[] inPoints, IReadOnlyList<Corner> inCorners, IReadOnlyList<int> inFace,
            CancellationToken inToken, out double outOrientation)
        {
            // sum oriented areas relative to the first corner and drop the dominant normal axis
            ReadOnlySpan<double> origin = inPoints.AsSpan(inCorners[inFace[0]].Point * 3, 3);
            double areaX = 0;
            double areaY = 0;
            double areaZ = 0;
            for (int index = 1; index < inFace.Count - 1; index++)
            {
                if ((index & 4095) == 0)
                {
                    inToken.ThrowIfCancellationRequested();
                }
                ReadOnlySpan<double> a = inPoints.AsSpan(inCorners[inFace[index]].Point * 3, 3);
                ReadOnlySpan<double> b = inPoints.AsSpan(inCorners[inFace[index + 1]].Point * 3, 3);
                areaX += (a[1] - origin[1]) * (b[2] - origin[2]) - (a[2] - origin[2]) * (b[1] - origin[1]);
                areaY += (a[2] - origin[2]) * (b[0] - origin[0]) - (a[0] - origin[0]) * (b[2] - origin[2]);
                areaZ += (a[0] - origin[0]) * (b[1] - origin[1]) - (a[1] - origin[1]) * (b[0] - origin[0]);
            }
            int axis = Math.Abs(areaX) >= Math.Abs(areaY) && Math.Abs(areaX) >= Math.Abs(areaZ) ? 0
                : Math.Abs(areaY) >= Math.Abs(areaZ) ? 1 : 2;
            double area = axis switch { 0 => areaX, 1 => areaY, _ => areaZ };
            if (!double.IsFinite(area) || area == 0)
            {
                throw new InvalidDataException("An FBX polygon has no finite projected area.");
            }
            outOrientation = Math.Sign(area);
            PolygonPoint[] points = new PolygonPoint[inFace.Count];
            int u = (axis + 1) % 3;
            int v = (axis + 2) % 3;
            for (int index = 0; index < points.Length; index++)
            {
                int first = inCorners[inFace[index]].Point * 3;
                points[index] = new PolygonPoint(inPoints[first + u] - origin[u], inPoints[first + v] - origin[v]);
            }
            return points;
        }

        private static void ValidateBoundary(PolygonPoint[] inPoints, CancellationToken inToken)
        {
            for (int first = 0; first < inPoints.Length; first++)
            {
                inToken.ThrowIfCancellationRequested();
                PolygonPoint a = inPoints[first];
                PolygonPoint b = inPoints[(first + 1) % inPoints.Length];
                if (a == b)
                {
                    throw new InvalidDataException("An FBX polygon has a zero-length edge.");
                }
                for (int second = first + 2; second < inPoints.Length; second++)
                {
                    if ((second & 4095) == 0)
                    {
                        inToken.ThrowIfCancellationRequested();
                    }
                    int end = (second + 1) % inPoints.Length;
                    if (first != end && Intersects(a, b, inPoints[second], inPoints[end]))
                    {
                        throw new InvalidDataException("An FBX polygon has intersecting edges.");
                    }
                }
            }
        }

        private static bool Intersects(PolygonPoint inA, PolygonPoint inB, PolygonPoint inC, PolygonPoint inD)
        {
            double abc = Cross(inA, inB, inC);
            double abd = Cross(inA, inB, inD);
            double cda = Cross(inC, inD, inA);
            double cdb = Cross(inC, inD, inB);
            if (((abc > 0 && abd < 0) || (abc < 0 && abd > 0)) && ((cda > 0 && cdb < 0) || (cda < 0 && cdb > 0)))
            {
                return true;
            }
            return (abc == 0 && IsBetween(inA, inB, inC)) || (abd == 0 && IsBetween(inA, inB, inD))
                || (cda == 0 && IsBetween(inC, inD, inA)) || (cdb == 0 && IsBetween(inC, inD, inB));
        }

        private static bool IsBetween(PolygonPoint inA, PolygonPoint inB, PolygonPoint inPoint) =>
            inPoint.X >= Math.Min(inA.X, inB.X) && inPoint.X <= Math.Max(inA.X, inB.X)
            && inPoint.Y >= Math.Min(inA.Y, inB.Y) && inPoint.Y <= Math.Max(inA.Y, inB.Y);

        private static bool IsEar(PolygonPoint[] inPoints, IReadOnlyList<int> inRemaining, int inPrevious, int inCenter, int inNext,
            double inOrientation, CancellationToken inToken)
        {
            PolygonPoint a = inPoints[inPrevious];
            PolygonPoint b = inPoints[inCenter];
            PolygonPoint c = inPoints[inNext];
            if (Cross(a, b, c) * inOrientation <= 0)
            {
                return false;
            }
            for (int index = 0; index < inRemaining.Count; index++)
            {
                if ((index & 4095) == 0)
                {
                    inToken.ThrowIfCancellationRequested();
                }
                int corner = inRemaining[index];
                if (corner != inPrevious && corner != inCenter && corner != inNext)
                {
                    PolygonPoint point = inPoints[corner];
                    if (Cross(a, b, point) * inOrientation >= 0 && Cross(b, c, point) * inOrientation >= 0 && Cross(c, a, point) * inOrientation >= 0)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        private static double Cross(PolygonPoint inA, PolygonPoint inB, PolygonPoint inC) =>
            (inB.X - inA.X) * (inC.Y - inA.Y) - (inB.Y - inA.Y) * (inC.X - inA.X);

        private static void AppendTriangle(int inA, int inB, int inC, bool inShouldFlipWinding, List<int> ioIndices)
        {
            ioIndices.Add(inA);
            ioIndices.Add(inShouldFlipWinding ? inC : inB);
            ioIndices.Add(inShouldFlipWinding ? inB : inC);
        }

        #endregion
    }

    internal sealed class MeshSkeleton
    {
        internal sealed record Bone(string Name);

        internal IReadOnlyList<Bone> Bones { get; }

        internal MeshSkeleton(IEnumerable<string> inNames)
        {
            Bones = inNames.Select(name => new Bone(name)).ToArray();
        }

        internal static MeshSkeleton CreateComposite(IReadOnlyList<Matrix4x4> inParts) =>
            new(Enumerable.Range(0, inParts.Count).Select(index => $"PART_{index}"));
    }

    internal static class MeshFbxDocument
    {
        internal sealed record Node(string Name, IReadOnlyList<object> Values, IReadOnlyList<Node> Children)
        {
            internal Node? Find(string inName) => Children.FirstOrDefault(child => child.Name == inName);
        }

        private const int c_maxDepth = 64;
        private const long c_maxBytes = 256L * 1024 * 1024;
        private static ReadOnlySpan<byte> BinarySignature => "Kaydara FBX Binary  \0\u001A\0"u8;

        internal static Node Read(string inPath, CancellationToken inToken)
        {
            inToken.ThrowIfCancellationRequested();
            using (FileStream stream = File.OpenRead(inPath))
            {
                if (stream.Length <= 0 || stream.Length > c_maxBytes)
                {
                    throw new InvalidDataException("The FBX file is empty or exceeds the supported file size.");
                }
                Span<byte> signature = stackalloc byte[BinarySignature.Length];
                int length = stream.ReadAtLeast(signature, signature.Length, false);
                if (length == signature.Length && signature.SequenceEqual(BinarySignature))
                {
                    using (BinaryReader reader = new(stream, Encoding.UTF8, leaveOpen: true))
                    {
                        uint version = reader.ReadUInt32();
                        ValidateVersion(version);
                        return new BinaryNodes(reader, version >= 7500, inToken).Read();
                    }
                }

                stream.Position = 0;
                using (StreamReader reader = new(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
                {
                    Node document = new TextNodes(reader, inToken).Read();
                    if (document.Find("FBXHeaderExtension")?.Find("FBXVersion")?.Values.FirstOrDefault() is not long version)
                    {
                        throw new InvalidDataException("The file has no FBX version.");
                    }
                    ValidateVersion(version);
                    return document;
                }
            }
        }

        private static void ValidateVersion(long inVersion)
        {
            if (inVersion is < 7000 or >= 8000)
            {
                throw new NotSupportedException($"FBX version {inVersion} is unsupported.");
            }
        }

        #region Binary FBX

        private sealed class BinaryNodes
        {
            private readonly BinaryReader m_reader;
            private readonly bool m_hasWideHeaders;
            private readonly int m_headerSize;
            private readonly CancellationToken m_token;
            private long m_valueBytes;

            internal BinaryNodes(BinaryReader inReader, bool inHasWideHeaders, CancellationToken inToken)
            {
                m_reader = inReader;
                m_hasWideHeaders = inHasWideHeaders;
                m_headerSize = inHasWideHeaders ? 25 : 13;
                m_token = inToken;
            }

            internal Node Read()
            {
                List<Node> nodes = new();
                while (ReadNode(m_reader.BaseStream.Length, 0) is { } node)
                {
                    nodes.Add(node);
                }
                return new Node(string.Empty, [], nodes);
            }

            private Node? ReadNode(long inLimit, int inDepth)
            {
                m_token.ThrowIfCancellationRequested();
                if (inDepth >= c_maxDepth)
                {
                    throw new InvalidDataException("The FBX node hierarchy is too deep.");
                }
                RequireBytes(m_headerSize, inLimit);
                ulong end = ReadHeaderValue();
                ulong count = ReadHeaderValue();
                ulong length = ReadHeaderValue();
                int nameLength = m_reader.ReadByte();
                if (end == 0 && count == 0 && length == 0 && nameLength == 0)
                {
                    return null;
                }
                if (end > (ulong)inLimit || end < (ulong)m_reader.BaseStream.Position + (uint)nameLength || nameLength == 0
                    || length > end - (ulong)m_reader.BaseStream.Position - (uint)nameLength || count > length)
                {
                    throw new InvalidDataException("The FBX node header exceeds its containing record.");
                }

                string name = Encoding.UTF8.GetString(ReadData(nameLength));
                long propertyEnd = m_reader.BaseStream.Position + (long)length;
                ReserveValues(64 + nameLength * sizeof(char) + checked((long)count * IntPtr.Size));
                object[] values = new object[(int)count];
                for (int index = 0; index < values.Length; index++)
                {
                    if ((index & 4095) == 0)
                    {
                        m_token.ThrowIfCancellationRequested();
                    }
                    RequireBytes(1, propertyEnd);
                    values[index] = ReadValue((char)m_reader.ReadByte(), propertyEnd);
                }
                if (m_reader.BaseStream.Position != propertyEnd)
                {
                    throw new InvalidDataException("The FBX property list length does not match its header.");
                }

                List<Node> children = new();
                while (m_reader.BaseStream.Position < (long)end)
                {
                    Node? child = ReadNode((long)end, inDepth + 1);
                    if (child is null)
                    {
                        if (m_reader.BaseStream.Position != (long)end)
                        {
                            throw new InvalidDataException("The FBX child terminator does not match its node length.");
                        }
                        break;
                    }
                    children.Add(child);
                }
                return new Node(name, values, children);
            }

            private ulong ReadHeaderValue() => m_hasWideHeaders ? m_reader.ReadUInt64() : m_reader.ReadUInt32();

            private object ReadValue(char inType, long inEnd)
            {
                int bytes = inType switch
                {
                    'B' or 'C' or 'Z' => 1, 'Y' => 2, 'I' or 'F' or 'S' or 'R' => 4,
                    'L' or 'D' => 8, 'b' or 'c' or 'i' or 'l' or 'f' or 'd' => 12,
                    _ => throw new InvalidDataException($"Unknown FBX property type {inType}.")
                };
                RequireBytes(bytes, inEnd);
                return inType switch
                {
                    'B' or 'C' => m_reader.ReadByte() != 0,
                    'Z' => (long)m_reader.ReadSByte(),
                    'Y' => (long)m_reader.ReadInt16(),
                    'I' => (long)m_reader.ReadInt32(),
                    'L' => m_reader.ReadInt64(),
                    'F' => (double)m_reader.ReadSingle(),
                    'D' => m_reader.ReadDouble(),
                    'S' => Encoding.UTF8.GetString(ReadBlob(inEnd)),
                    'R' => ReadBlob(inEnd),
                    'b' or 'c' => ReadArray(inEnd, sizeof(byte), reader => reader.ReadByte()),
                    'i' => ReadArray(inEnd, sizeof(int), reader => reader.ReadInt32()),
                    'l' => ReadArray(inEnd, sizeof(long), reader => reader.ReadInt64()),
                    'f' => ReadArray(inEnd, sizeof(float), reader => reader.ReadSingle()),
                    _ => ReadArray(inEnd, sizeof(double), reader => reader.ReadDouble())
                };
            }

            private byte[] ReadBlob(long inEnd)
            {
                uint length = m_reader.ReadUInt32();
                RequireBytes(length, inEnd);
                ReserveValues(length);
                return ReadData((int)length);
            }

            private T[] ReadArray<T>(long inEnd, int inStride, Func<BinaryReader, T> inRead)
            {
                uint count = m_reader.ReadUInt32();
                uint encoding = m_reader.ReadUInt32();
                uint length = m_reader.ReadUInt32();
                long decodedSize = (long)count * inStride;
                RequireBytes(length, inEnd);
                ReserveValues(decodedSize);
                if (encoding == 0 && length == decodedSize)
                {
                    return ReadElements(m_reader, (int)count, inRead);
                }
                if (encoding == 1)
                {
                    using (MemoryStream input = new(ReadData((int)length), writable: false))
                    using (ZLibStream inflate = new(input, CompressionMode.Decompress))
                    using (BinaryReader array = new(inflate))
                    {
                        T[] values = ReadElements(array, (int)count, inRead);
                        if (inflate.ReadByte() != -1)
                        {
                            throw new InvalidDataException("The FBX compressed array exceeds its declared length.");
                        }
                        return values;
                    }
                }
                throw new InvalidDataException("The FBX array has an invalid length or encoding.");
            }

            private T[] ReadElements<T>(BinaryReader inReader, int inCount, Func<BinaryReader, T> inRead)
            {
                T[] values = new T[inCount];
                for (int index = 0; index < values.Length; index++)
                {
                    if ((index & 4095) == 0)
                    {
                        m_token.ThrowIfCancellationRequested();
                    }
                    values[index] = inRead(inReader);
                }
                return values;
            }

            private byte[] ReadData(int inLength)
            {
                byte[] data = m_reader.ReadBytes(inLength);
                if (data.Length != inLength)
                {
                    throw new EndOfStreamException("The FBX record is truncated.");
                }
                return data;
            }

            private void RequireBytes(long inLength, long inEnd)
            {
                if (inLength > inEnd - m_reader.BaseStream.Position)
                {
                    throw new InvalidDataException("The FBX record exceeds its containing node.");
                }
            }

            private void ReserveValues(long inLength)
            {
                m_valueBytes += inLength;
                if (m_valueBytes > c_maxBytes)
                {
                    throw new InvalidDataException("The decoded FBX data exceeds the supported size.");
                }
            }
        }

        #endregion

        #region Text FBX

        private sealed class TextNodes
        {
            private readonly TextReader m_reader;
            private readonly CancellationToken m_token;
            private long m_valueBytes;
            private int m_characters;

            internal TextNodes(TextReader inReader, CancellationToken inToken)
            {
                m_reader = inReader;
                m_token = inToken;
            }

            internal Node Read() => new(string.Empty, [], ReadChildren(0));

            private List<Node> ReadChildren(int inDepth)
            {
                if (inDepth >= c_maxDepth)
                {
                    throw new InvalidDataException("The FBX node hierarchy is too deep.");
                }
                List<Node> children = new();
                SkipTrivia();
                while (m_reader.Peek() is not (-1 or '}'))
                {
                    m_token.ThrowIfCancellationRequested();
                    children.Add(ReadNode(inDepth));
                    SkipTrivia();
                }
                if (inDepth != 0)
                {
                    Expect('}');
                }
                else if (m_reader.Peek() != -1)
                {
                    throw new InvalidDataException("The FBX document ends with an unexpected brace.");
                }
                return children;
            }

            private Node ReadNode(int inDepth)
            {
                string name = ReadWord();
                SkipHorizontal();
                Expect(':');
                SkipHorizontal();
                ReserveValues(64 + name.Length * sizeof(char));
                if (m_reader.Peek() == '*')
                {
                    return new Node(name, [ReadArray()], []);
                }

                List<object> values = new();
                while (m_reader.Peek() is not (-1 or '{' or '}' or '\r' or '\n' or ';'))
                {
                    object value = ReadValue();
                    ReserveValues(24 + (value is string text ? text.Length * sizeof(char) : 0));
                    values.Add(value);
                    SkipHorizontal();
                    if (m_reader.Peek() != ',')
                    {
                        break;
                    }
                    ReadCharacter();
                    SkipTrivia();
                }
                SkipTrivia();
                if (m_reader.Peek() != '{')
                {
                    return new Node(name, values, []);
                }
                ReadCharacter();
                return new Node(name, values, ReadChildren(inDepth + 1));
            }

            private double[] ReadArray()
            {
                Expect('*');
                string size = ReadWord();
                if (!int.TryParse(size, NumberStyles.None, CultureInfo.InvariantCulture, out int count))
                {
                    throw new InvalidDataException("The FBX array count is invalid.");
                }
                ReserveValues((long)count * sizeof(double));
                SkipTrivia();
                Expect('{');
                SkipTrivia();
                Expect('a');
                SkipHorizontal();
                Expect(':');
                SkipTrivia();
                double[] data = new double[count];
                for (int index = 0; index < count; index++)
                {
                    if (index > 0)
                    {
                        Expect(',');
                        SkipTrivia();
                    }
                    if (!double.TryParse(ReadWord(), NumberStyles.Float, CultureInfo.InvariantCulture, out data[index]))
                    {
                        throw new InvalidDataException("The FBX array contains an invalid number.");
                    }
                    SkipTrivia();
                }
                if (m_reader.Peek() == ',')
                {
                    ReadCharacter();
                    SkipTrivia();
                }
                Expect('}');
                return data;
            }

            private object ReadValue()
            {
                if (m_reader.Peek() == '"')
                {
                    return ReadString();
                }
                string word = ReadWord();
                if (long.TryParse(word, NumberStyles.Integer, CultureInfo.InvariantCulture, out long integer))
                {
                    return integer;
                }
                return double.TryParse(word, NumberStyles.Float, CultureInfo.InvariantCulture, out double number) ? (object)number : word;
            }

            private string ReadString()
            {
                Expect('"');
                StringBuilder value = new();
                while (m_reader.Peek() is not (-1 or '\r' or '\n'))
                {
                    char character = (char)ReadCharacter();
                    if (character == '"')
                    {
                        return value.ToString();
                    }
                    if (character == '\\' && m_reader.Peek() == '"')
                    {
                        character = (char)ReadCharacter();
                    }
                    value.Append(character);
                }
                throw new InvalidDataException("The FBX file contains an unterminated quoted value.");
            }

            private string ReadWord()
            {
                StringBuilder word = new();
                while (m_reader.Peek() is int next && next != -1 && !char.IsWhiteSpace((char)next)
                       && next is not (':' or ',' or '{' or '}' or '"' or ';'))
                {
                    word.Append((char)ReadCharacter());
                }
                return word.Length > 0 ? word.ToString() : throw new InvalidDataException("Expected an FBX word or number.");
            }

            private void SkipHorizontal()
            {
                while (m_reader.Peek() is ' ' or '\t')
                {
                    ReadCharacter();
                }
            }

            private void SkipTrivia()
            {
                while (m_reader.Peek() is int next && next >= 0)
                {
                    if (char.IsWhiteSpace((char)next))
                    {
                        ReadCharacter();
                    }
                    else if (next == ';')
                    {
                        while (m_reader.Peek() is not (-1 or '\r' or '\n'))
                        {
                            ReadCharacter();
                        }
                    }
                    else
                    {
                        return;
                    }
                }
            }

            private void Expect(char inCharacter)
            {
                if (ReadCharacter() != inCharacter)
                {
                    throw new InvalidDataException($"Expected '{inCharacter}' in the FBX file.");
                }
            }

            private int ReadCharacter()
            {
                if ((m_characters++ & 4095) == 0)
                {
                    m_token.ThrowIfCancellationRequested();
                }
                return m_reader.Read();
            }

            private void ReserveValues(long inLength)
            {
                m_valueBytes += inLength;
                if (m_valueBytes > c_maxBytes)
                {
                    throw new InvalidDataException("The decoded FBX data exceeds the supported size.");
                }
            }
        }

        #endregion
    }

    #endregion
#nullable restore
}
