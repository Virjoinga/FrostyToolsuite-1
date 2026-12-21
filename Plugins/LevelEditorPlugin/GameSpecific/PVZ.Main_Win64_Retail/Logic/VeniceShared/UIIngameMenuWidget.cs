using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIIngameMenuWidgetData")]
	public class UIIngameMenuWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIIngameMenuWidget";

		public UIIngameMenuWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

