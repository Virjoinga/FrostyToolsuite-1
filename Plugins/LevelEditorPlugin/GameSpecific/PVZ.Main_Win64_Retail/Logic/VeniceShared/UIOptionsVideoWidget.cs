using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIOptionsVideoWidgetData")]
	public class UIOptionsVideoWidget : UIOptionsListWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIOptionsVideoWidget";

		public UIOptionsVideoWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

