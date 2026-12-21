using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SyncedStringEntityData")]
	public class SyncedStringEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SyncedString";

		public SyncedStringEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

