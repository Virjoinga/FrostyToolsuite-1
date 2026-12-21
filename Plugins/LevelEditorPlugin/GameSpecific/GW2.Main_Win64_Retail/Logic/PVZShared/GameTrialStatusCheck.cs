using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "GameTrialStatusCheckData")]
	public class GameTrialStatusCheck : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "GameTrialStatusCheck";

		public GameTrialStatusCheck(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

