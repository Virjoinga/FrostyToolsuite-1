using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIServerBrowserFiltersWidgetData")]
	public class UIServerBrowserFiltersWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIServerBrowserFiltersWidget";

		public UIServerBrowserFiltersWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

