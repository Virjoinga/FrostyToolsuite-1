using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TeamTriggerFilterEntityData")]
	public class TeamTriggerFilterEntity : TriggerFilterEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TeamTriggerFilter";

		public TeamTriggerFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

