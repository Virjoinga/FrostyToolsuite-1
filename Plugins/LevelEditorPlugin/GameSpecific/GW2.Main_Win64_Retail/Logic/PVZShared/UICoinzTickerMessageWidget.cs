using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UICoinzTickerMessageWidgetData")]
	public class UICoinzTickerMessageWidget : UITickerMessageWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICoinzTickerMessageWidget";

		public UICoinzTickerMessageWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

