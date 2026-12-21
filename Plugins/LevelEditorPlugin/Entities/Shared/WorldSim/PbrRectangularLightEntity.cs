using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using LevelEditorPlugin.Managers;
using LevelEditorPlugin.Render.Proxies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using Vortice.Mathematics;
using LevelEditorPlugin.Render;

namespace LevelEditorPlugin.Entities
{
    [ExcludeGames(GW1 = true)]
    [EntityBinding(DataType = "PbrRectangularLightEntityData")]
    public class PbrRectangularLightEntity : SpatialEntity
    {
        public new dynamic Data => data;

        public ObjRenderable SpriteData { get; private set; }

        public PbrRectangularLightEntity(dynamic inData, Entity inParent)
            : base((object)inData, inParent)
        {
        }

        public override void CreateRenderProxy(List<RenderProxy> proxies, RenderCreateState state)
        {
            SpriteData = LoadedMeshManager.Instance.LoadMesh(state, "Sprite");
            proxies.Add(new SpriteRenderProxy(state, this, SpriteData, "RectLight", new Color4(Data.Color.x, Data.Color.y, Data.Color.z, 1.0f)));

            SetFlags(EntityFlags.RenderProxyGenerated);
        }

        public override void Destroy()
        {
            LoadedMeshManager.Instance.UnloadMesh(SpriteData);
        }
    }
}