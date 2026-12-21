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
using Vortice.Mathematics;
using D3D11 = Vortice.Direct3D11;

namespace LevelEditorPlugin.Entities
{
    [ExcludeGames(GW1 = true)]
    [EntityBinding(DataType = "PbrSphereLightEntityData")]
    public class PbrSphereLightEntity : SpatialEntity
    {
        public new dynamic Data => data;

        public ObjRenderable SpriteData { get; private set; }

        public PbrSphereLightEntity(dynamic inData, Entity inParent)
            : base((object)inData, inParent)
        {
        }

        public override void CreateRenderProxy(List<RenderProxy> proxies, RenderCreateState state)
        {
            SpriteData = LoadedMeshManager.Instance.LoadMesh(state, "Sprite");
            proxies.Add(new SpriteRenderProxy(state, this, SpriteData, "PointLight", new Color4(Data.Color.x, Data.Color.y, Data.Color.z, 1.0f)));

            SetFlags(EntityFlags.RenderProxyGenerated);
        }

        public override void Destroy()
        {
            LoadedMeshManager.Instance.UnloadMesh(SpriteData);
        }
    }
}