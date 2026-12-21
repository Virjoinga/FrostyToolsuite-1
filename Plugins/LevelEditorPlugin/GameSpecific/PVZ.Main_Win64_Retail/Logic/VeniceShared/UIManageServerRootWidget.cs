using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIManageServerRootWidgetData")]
	public class UIManageServerRootWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIManageServerRootWidget";

		public UIManageServerRootWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

