using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "StaticModelTriggerFilterEntityData")]
	public class StaticModelTriggerFilterEntity : TriggerFilterEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "StaticModelTriggerFilter";

		public StaticModelTriggerFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

