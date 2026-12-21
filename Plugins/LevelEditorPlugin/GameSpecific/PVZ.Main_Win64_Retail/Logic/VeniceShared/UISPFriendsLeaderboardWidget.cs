using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISPFriendsLeaderboardWidgetData")]
	public class UISPFriendsLeaderboardWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISPFriendsLeaderboardWidget";

		public UISPFriendsLeaderboardWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

