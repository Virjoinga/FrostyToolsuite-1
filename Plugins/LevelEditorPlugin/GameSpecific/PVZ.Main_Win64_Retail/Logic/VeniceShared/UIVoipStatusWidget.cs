using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIVoipStatusWidgetData")]
	public class UIVoipStatusWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIVoipStatusWidget";

		public UIVoipStatusWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

