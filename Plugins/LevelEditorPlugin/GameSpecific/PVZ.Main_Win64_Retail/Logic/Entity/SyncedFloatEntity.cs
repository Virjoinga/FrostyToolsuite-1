using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SyncedFloatEntityData")]
	public class SyncedFloatEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SyncedFloat";

		public SyncedFloatEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

