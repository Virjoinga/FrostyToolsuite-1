using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DebugMenuItemEntityData")]
	public class DebugMenuItemEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DebugMenuItem";

		public DebugMenuItemEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

