using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZAirStrikeActionData")]
	public class PVZAirStrikeAction : PVZCommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZAirStrikeAction";

		public PVZAirStrikeAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

