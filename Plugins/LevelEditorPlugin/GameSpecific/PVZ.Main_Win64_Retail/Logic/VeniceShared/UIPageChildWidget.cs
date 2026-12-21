using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIPageChildWidgetData")]
	public class UIPageChildWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPageChildWidget";

		public UIPageChildWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

