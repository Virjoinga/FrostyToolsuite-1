using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISPLoadingWidgetData")]
	public class UISPLoadingWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISPLoadingWidget";

		public UISPLoadingWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

