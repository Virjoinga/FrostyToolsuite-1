using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIGenericWidgetData")]
	public class UIGenericWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIGenericWidget";

		public UIGenericWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

