using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "LevelDescriptionOverrideEntityData")]
	public class LevelDescriptionOverrideEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "LevelDescriptionOverride";

		public LevelDescriptionOverrideEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

