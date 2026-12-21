using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISensingIndicatorWidgetData")]
	public class UISensingIndicatorWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISensingIndicatorWidget";

		public UISensingIndicatorWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

