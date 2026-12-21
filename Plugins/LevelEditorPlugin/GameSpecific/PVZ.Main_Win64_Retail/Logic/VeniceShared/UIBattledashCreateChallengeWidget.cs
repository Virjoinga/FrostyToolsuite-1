using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBattledashCreateChallengeWidgetData")]
	public class UIBattledashCreateChallengeWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBattledashCreateChallengeWidget";

		public UIBattledashCreateChallengeWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

