using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIObjectiveStatusBarWidgetData")]
	public class UIObjectiveStatusBarWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIObjectiveStatusBarWidget";

		public UIObjectiveStatusBarWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

