using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBattledashCreateChallengeConfirmWidgetData")]
	public class UIBattledashCreateChallengeConfirmWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBattledashCreateChallengeConfirmWidget";

		public UIBattledashCreateChallengeConfirmWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

