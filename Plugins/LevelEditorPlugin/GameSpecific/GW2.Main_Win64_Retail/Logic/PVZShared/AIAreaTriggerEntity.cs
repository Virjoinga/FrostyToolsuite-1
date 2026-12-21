using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AIAreaTriggerEntityData")]
	public class AIAreaTriggerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIAreaTrigger";

		public AIAreaTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

