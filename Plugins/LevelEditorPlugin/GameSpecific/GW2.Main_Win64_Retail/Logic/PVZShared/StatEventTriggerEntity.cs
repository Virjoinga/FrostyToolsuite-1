using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "StatEventTriggerEntityData")]
	public class StatEventTriggerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "StatEventTrigger";

		public StatEventTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

