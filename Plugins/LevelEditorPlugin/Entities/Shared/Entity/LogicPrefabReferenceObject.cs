using LevelEditorPlugin.Library;
using LevelEditorPlugin.Editors;
using LevelEditorPlugin.Managers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditorPlugin.Entities
{
    [ExcludeGames(GW1 = true)]
    [EntityBinding(DataType = "LogicPrefabReferenceObjectData")]
    public class LogicPrefabReferenceObject : LogicReferenceObject
    {
        public new dynamic Data => data;
        public new Assets.LogicPrefabBlueprint Blueprint => blueprint as Assets.LogicPrefabBlueprint;

        public LogicPrefabReferenceObject(dynamic inData, Entity inParent, EntityWorld inWorld)
            : base((object)inData, inParent, inWorld)
        {
        }

        public LogicPrefabReferenceObject(dynamic inData, Entity inParent)
            : this((object)inData, inParent, null)
        {
        }

        public override void AddEntity(Entity inEntity)
        {
            inEntity.SetParent(this);
            Blueprint.Data.Objects.Add(new FrostySdk.Ebx.PointerRef(inEntity.GetRawData()));
        }

        public override void RemoveEntity(Entity inEntity)
        {
            Guid instanceGuid = inEntity.InstanceGuid;
            Blueprint.Data.Objects.Remove(EbxHelper.Items((object)Blueprint.Data.Objects).FirstOrDefault(p => LevelEditorPlugin.Editors.Utils.GetInstanceGuid(p) == instanceGuid));
        }

        protected override void Initialize()
        {
            blueprint = LoadedAssetManager.Instance.LoadAsset<Assets.LogicPrefabBlueprint>(this, Data.Blueprint);
        }

        public override void Destroy()
        {
            LoadedAssetManager.Instance.UnloadAsset(blueprint);
            base.Destroy();
        }
    }
}