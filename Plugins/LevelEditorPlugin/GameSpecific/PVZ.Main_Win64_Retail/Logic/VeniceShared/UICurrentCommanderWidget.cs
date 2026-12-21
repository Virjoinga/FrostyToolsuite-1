using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICurrentCommanderWidgetData")]
	public class UICurrentCommanderWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICurrentCommanderWidget";

		public UICurrentCommanderWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

