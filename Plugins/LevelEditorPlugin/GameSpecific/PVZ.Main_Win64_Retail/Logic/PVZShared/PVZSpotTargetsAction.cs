using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZSpotTargetsActionData")]
	public class PVZSpotTargetsAction : PVZResurrectionAction
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZSpotTargetsAction";

		public PVZSpotTargetsAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

