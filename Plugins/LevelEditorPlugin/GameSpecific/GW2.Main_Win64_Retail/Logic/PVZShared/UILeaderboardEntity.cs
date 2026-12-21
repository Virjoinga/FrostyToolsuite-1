using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UILeaderboardEntityData")]
	public class UILeaderboardEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UILeaderboard";

		public UILeaderboardEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

