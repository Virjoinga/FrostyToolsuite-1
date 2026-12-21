using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SyncedBoolEntityData")]
	public class SyncedBoolEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SyncedBool";

		public SyncedBoolEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

