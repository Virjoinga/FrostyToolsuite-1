using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICustomEmblemWidgetData")]
	public class UICustomEmblemWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICustomEmblemWidget";

		public UICustomEmblemWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

