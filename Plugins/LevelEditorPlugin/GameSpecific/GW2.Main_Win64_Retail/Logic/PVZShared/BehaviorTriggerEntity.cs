using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BehaviorTriggerEntityData")]
	public class BehaviorTriggerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BehaviorTrigger";

		public BehaviorTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

