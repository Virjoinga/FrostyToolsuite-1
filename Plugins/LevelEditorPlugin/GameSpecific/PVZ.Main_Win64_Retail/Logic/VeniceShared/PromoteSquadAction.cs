using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PromoteSquadActionData")]
	public class PromoteSquadAction : CommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "PromoteSquadAction";

		public PromoteSquadAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

