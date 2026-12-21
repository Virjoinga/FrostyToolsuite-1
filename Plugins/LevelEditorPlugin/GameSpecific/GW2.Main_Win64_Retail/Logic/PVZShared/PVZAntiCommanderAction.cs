using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZAntiCommanderActionData")]
	public class PVZAntiCommanderAction : PVZCommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZAntiCommanderAction";

		public PVZAntiCommanderAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

