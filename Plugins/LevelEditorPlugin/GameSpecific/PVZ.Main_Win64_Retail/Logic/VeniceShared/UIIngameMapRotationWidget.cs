using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIIngameMapRotationWidgetData")]
	public class UIIngameMapRotationWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIIngameMapRotationWidget";

		public UIIngameMapRotationWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

