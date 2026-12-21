using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "HighValueTargetActionData")]
	public class HighValueTargetAction : CommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "HighValueTargetAction";

		public HighValueTargetAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

