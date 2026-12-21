using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SubLevelVisibleEntityData")]
	public class SubLevelVisibleEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SubLevelVisible";

		public SubLevelVisibleEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

