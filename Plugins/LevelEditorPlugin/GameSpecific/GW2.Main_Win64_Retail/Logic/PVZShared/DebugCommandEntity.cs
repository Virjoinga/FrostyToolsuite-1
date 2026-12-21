using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DebugCommandEntityData")]
	public class DebugCommandEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DebugCommand";

		public DebugCommandEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

