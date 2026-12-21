using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "EarlyWarningActionData")]
	public class EarlyWarningAction : CommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "EarlyWarningAction";

		public EarlyWarningAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

