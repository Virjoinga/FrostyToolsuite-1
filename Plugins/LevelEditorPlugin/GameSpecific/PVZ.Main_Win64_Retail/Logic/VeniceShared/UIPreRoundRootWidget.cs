using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIPreRoundRootWidgetData")]
	public class UIPreRoundRootWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPreRoundRootWidget";

		public UIPreRoundRootWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

