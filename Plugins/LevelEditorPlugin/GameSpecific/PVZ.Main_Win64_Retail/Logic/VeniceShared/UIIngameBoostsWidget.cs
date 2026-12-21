using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIIngameBoostsWidgetData")]
	public class UIIngameBoostsWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIIngameBoostsWidget";

		public UIIngameBoostsWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

