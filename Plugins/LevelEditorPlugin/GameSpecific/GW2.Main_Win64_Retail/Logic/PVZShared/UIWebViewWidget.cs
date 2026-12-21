using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIWebViewWidgetData")]
	public class UIWebViewWidget : UILegacyWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIWebViewWidget";

		public UIWebViewWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

