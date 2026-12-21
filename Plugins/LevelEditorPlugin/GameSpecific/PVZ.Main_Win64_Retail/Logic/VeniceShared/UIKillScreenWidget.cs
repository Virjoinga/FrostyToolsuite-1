using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIKillScreenWidgetData")]
	public class UIKillScreenWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIKillScreenWidget";

		public UIKillScreenWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

