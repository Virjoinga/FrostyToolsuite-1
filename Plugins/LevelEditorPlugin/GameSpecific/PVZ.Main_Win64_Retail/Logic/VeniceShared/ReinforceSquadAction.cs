using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ReinforceSquadActionData")]
	public class ReinforceSquadAction : CommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "ReinforceSquadAction";

		public ReinforceSquadAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

