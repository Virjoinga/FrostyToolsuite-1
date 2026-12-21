using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIVideoPlayerWidgetData")]
	public class UIVideoPlayerWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIVideoPlayerWidget";

		public UIVideoPlayerWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

