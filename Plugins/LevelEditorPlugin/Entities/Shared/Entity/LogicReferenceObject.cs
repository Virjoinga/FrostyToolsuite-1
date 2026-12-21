using LevelEditorPlugin.Library;
using LevelEditorPlugin.Editors;
using LevelEditorPlugin.Managers;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true)]
	[EntityBinding(DataType = "LogicReferenceObjectData")]
	public class LogicReferenceObject : ReferenceObject, INotRealSpatialEntity
	{
		public new dynamic Data => data;

		public LogicReferenceObject(dynamic inData, Entity inParent, EntityWorld inWorld)
			: base((object)inData, inParent, inWorld)
		{
		}

		public LogicReferenceObject(dynamic inData, Entity inParent)
			: this((object)inData, inParent, null)
		{
		}

        public override void SetDefaultValues()
        {
            base.SetDefaultValues();
			Data.LocalPlayerId = EbxHelper.Enum("LocalPlayerId", "LocalPlayerId_Invalid");
		}
    }
}
