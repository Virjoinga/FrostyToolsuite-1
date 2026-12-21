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

namespace LevelEditorPlugin.Entities
{
    [EntityBinding(DataType = "MeshProxyEntityData")]
    public class MeshProxyEntity : SpatialEntity
    {
        public new dynamic Data => data;
        public Assets.MeshAsset Mesh { get; private set; }

        public MeshProxyEntity(dynamic inData, Entity inParent)
            : base((object)inData, inParent)
        {
            Mesh = LoadedAssetManager.Instance.LoadAsset<Assets.MeshAsset>(this, Data.Mesh);
        }

        public override void CreateRenderProxy(List<RenderProxy> proxies, RenderCreateState state)
        {
            Mesh.LoadResource(state);
            proxies.Add(new ModelRenderProxy(state, this));

            SetFlags(EntityFlags.RenderProxyGenerated);
        }

        public override void Destroy()
        {
            LoadedAssetManager.Instance.UnloadAsset(Mesh);
        }
    }
}
