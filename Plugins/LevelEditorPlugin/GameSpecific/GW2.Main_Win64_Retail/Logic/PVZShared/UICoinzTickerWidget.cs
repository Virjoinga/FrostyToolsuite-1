using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UICoinzTickerWidgetData")]
	public class UICoinzTickerWidget : UITickerWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICoinzTickerWidget";

		public UICoinzTickerWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

