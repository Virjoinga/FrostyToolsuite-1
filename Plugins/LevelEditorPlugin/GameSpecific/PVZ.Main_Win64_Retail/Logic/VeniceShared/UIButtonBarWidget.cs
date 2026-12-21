using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIButtonBarWidgetData")]
	public class UIButtonBarWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIButtonBarWidget";

		public UIButtonBarWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

