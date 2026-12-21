using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBigMapWidgetData")]
	public class UIBigMapWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBigMapWidget";

		public UIBigMapWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

