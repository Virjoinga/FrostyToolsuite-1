using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "WinningTeamEntityData")]
	public class WinningTeamEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "WinningTeam";

		public WinningTeamEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

