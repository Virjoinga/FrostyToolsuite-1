using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AISetBehaviorEntityData")]
	public class AISetBehaviorEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AISetBehavior";

		public AISetBehaviorEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

