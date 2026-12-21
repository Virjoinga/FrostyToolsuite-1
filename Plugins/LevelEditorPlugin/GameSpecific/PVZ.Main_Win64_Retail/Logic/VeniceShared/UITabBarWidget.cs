using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UITabBarWidgetData")]
	public class UITabBarWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UITabBarWidget";

		public UITabBarWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

