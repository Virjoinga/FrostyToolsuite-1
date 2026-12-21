using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIMinimapVisualWidgetData")]
	public class UIMinimapVisualWidget : UILegacyWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIMinimapVisualWidget";

		public UIMinimapVisualWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

