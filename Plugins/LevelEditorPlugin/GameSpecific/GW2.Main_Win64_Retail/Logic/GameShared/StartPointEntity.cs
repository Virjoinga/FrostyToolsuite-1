using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "StartPointEntityData")]
	public class StartPointEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "StartPoint";

		public StartPointEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

