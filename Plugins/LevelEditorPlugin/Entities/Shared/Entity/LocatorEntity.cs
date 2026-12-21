using LevelEditorPlugin.Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Frosty.Core.Viewport;
using FrostySdk;
using LevelEditorPlugin.Managers;
using LevelEditorPlugin.Render;
using LevelEditorPlugin.Render.Proxies;
using System.Numerics;
using D3D11 = Vortice.Direct3D11;

namespace LevelEditorPlugin.Entities
{
    [EntityBinding(DataType = "LocatorEntityData")]
    public class LocatorEntity : SpatialEntity
    {
        public new dynamic Data => data;

        public ObjRenderable MeshData { get; private set; }

        public LocatorEntity(dynamic inData, Entity inParent)
            : base((object)inData, inParent)
        {
        }

        public override void CreateRenderProxy(List<RenderProxy> proxies, RenderCreateState state)
        {
            MeshData = LoadedMeshManager.Instance.LoadMesh(state, "Sprite");
            proxies.Add(new SpriteRenderProxy(state, this, MeshData, "Location"));

            SetFlags(EntityFlags.RenderProxyGenerated);
        }

        public override void Destroy()
        {
            LoadedMeshManager.Instance.UnloadMesh(MeshData);
        }
    }
}
