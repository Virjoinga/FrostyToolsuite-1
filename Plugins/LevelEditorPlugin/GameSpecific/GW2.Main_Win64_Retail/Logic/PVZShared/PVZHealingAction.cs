using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZHealingActionData")]
	public class PVZHealingAction : PVZResurrectionAction
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZHealingAction";

		public PVZHealingAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

