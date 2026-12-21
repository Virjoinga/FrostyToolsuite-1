using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AutoTeamEntityData")]
	public class AutoTeamEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AutoTeam";

		public AutoTeamEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

