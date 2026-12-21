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
    [ExcludeGames(GW1 = true)]
    [EntityBinding(DataType = "EffectReferenceObjectData")]
    public class EffectReferenceObject : SpatialReferenceObject
    {
        public new dynamic Data => data;
        public new Assets.EffectBlueprint Blueprint => blueprint as Assets.EffectBlueprint;
        public new EffectEntity RootEntity => entities[0] as EffectEntity;
        public override IEnumerable<ConnectionDesc> Events
        {
            get => new List<ConnectionDesc>()
            {
                new ConnectionDesc("Start", Direction.In),
                new ConnectionDesc("Stop", Direction.In)
            };
        }

        public EffectReferenceObject(dynamic inData, Entity inParent)
            : base((object)inData, inParent)
        {
        }

        protected override void Initialize()
        {
            blueprint = LoadedAssetManager.Instance.LoadAsset<Assets.EffectBlueprint>(this, Data.Blueprint);
        }

        public override void Destroy()
        {
            LoadedAssetManager.Instance.UnloadAsset(Blueprint);
        }
    }
}