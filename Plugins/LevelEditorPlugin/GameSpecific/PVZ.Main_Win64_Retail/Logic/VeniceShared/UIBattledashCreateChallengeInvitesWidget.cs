using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBattledashCreateChallengeInvitesWidgetData")]
	public class UIBattledashCreateChallengeInvitesWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBattledashCreateChallengeInvitesWidget";

		public UIBattledashCreateChallengeInvitesWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

