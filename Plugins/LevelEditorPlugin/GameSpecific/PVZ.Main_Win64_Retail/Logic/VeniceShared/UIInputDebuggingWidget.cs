using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIInputDebuggingWidgetData")]
	public class UIInputDebuggingWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIInputDebuggingWidget";

		public UIInputDebuggingWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

