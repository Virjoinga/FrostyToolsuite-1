using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIServerBrowserWidgetData")]
	public class UIServerBrowserWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIServerBrowserWidget";

		public UIServerBrowserWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

