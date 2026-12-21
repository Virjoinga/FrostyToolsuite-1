using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ControllableTriggerFilterEntityData")]
	public class ControllableTriggerFilterEntity : TriggerFilterEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ControllableTriggerFilter";

		public ControllableTriggerFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

