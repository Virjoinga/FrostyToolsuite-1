using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIOptionSelectorWidgetData")]
	public class UIOptionSelectorWidget : UIPageChildWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIOptionSelectorWidget";

		public UIOptionSelectorWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

