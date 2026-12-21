using LevelEditorPlugin.Library;
using Frosty.Core;
using Frosty.Core.Viewport;
using FrostySdk.IO;
using LevelEditorPlugin.Editors;
using LevelEditorPlugin.Entities;
using LevelEditorPlugin.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace LevelEditorPlugin.Assets
{
    [AssetBinding(DataType = "MeshAsset")]
    public class MeshAsset : Asset
    {
        public dynamic Data => data;
        public Render.MeshRenderable MeshData { get; private set; }

        private GenericAsset lodGroup;

        public MeshAsset(Guid fileGuid, dynamic inData)
            : base(fileGuid, (object)inData)
        {
            lodGroup = LoadedAssetManager.Instance.LoadAsset<GenericAsset>(this, Data.LodGroup);
        }

        public void LoadResource(RenderCreateState state)
        {
            if (MeshData == null)
            {
                Resources.MeshSet meshSet = App.AssetManager.GetResAs<Resources.MeshSet>(App.AssetManager.GetResEntry(Data.MeshSetResource));
                MeshData = new Render.MeshRenderable(state, meshSet, FileGuid, lodGroup.Data, new MeshSetPlugin.Render.MeshRenderSkeleton());
            }
        }

        public override void Dispose()
        {
            if (MeshData != null)
                MeshData.Dispose();

            LoadedAssetManager.Instance.UnloadAsset(lodGroup);
        }
    }

    [AssetBinding(DataType = "SkinnedMeshAsset")]
    public class SkinnedMeshAsset : MeshAsset
    {
        public SkinnedMeshAsset(Guid fileGuid, dynamic inData)
            : base(fileGuid, (object)inData)
        {
        }
    }

    [AssetBinding(DataType = "RigidMeshAsset")]
    public class RigidMeshAsset : MeshAsset
    {
        public RigidMeshAsset(Guid fileGuid, dynamic inData)
            : base(fileGuid, (object)inData)
        {
        }
    }

    [AssetBinding(DataType = "CompositeMeshAsset")]
    public class CompositeMeshAsset : MeshAsset
    {
        public CompositeMeshAsset(Guid fileGuid, dynamic inData)
            : base(fileGuid, (object)inData)
        {
        }
    }
}
