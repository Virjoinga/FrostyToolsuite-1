using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZButtonWidgetData")]
	public class PVZButtonWidget : PVZUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZButtonWidget";

		public PVZButtonWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

