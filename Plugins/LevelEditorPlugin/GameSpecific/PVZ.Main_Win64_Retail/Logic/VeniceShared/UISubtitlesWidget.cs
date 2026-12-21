using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISubtitlesWidgetData")]
	public class UISubtitlesWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISubtitlesWidget";

		public UISubtitlesWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

