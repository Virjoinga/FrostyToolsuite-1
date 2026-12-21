using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DebugTestEntityData")]
	public class DebugTestEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DebugTest";

		public DebugTestEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

