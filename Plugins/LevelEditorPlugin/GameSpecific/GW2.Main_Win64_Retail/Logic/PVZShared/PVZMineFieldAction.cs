using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZMineFieldActionData")]
	public class PVZMineFieldAction : PVZCommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZMineFieldAction";

		public PVZMineFieldAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

