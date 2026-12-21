using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DebugPropertySyncEntityData")]
	public class DebugPropertySyncEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DebugPropertySync";

		public DebugPropertySyncEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

