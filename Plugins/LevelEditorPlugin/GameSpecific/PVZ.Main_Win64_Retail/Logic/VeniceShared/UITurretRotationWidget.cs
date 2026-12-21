using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UITurretRotationWidgetData")]
	public class UITurretRotationWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UITurretRotationWidget";

		public UITurretRotationWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

