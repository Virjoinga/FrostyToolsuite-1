using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIDeployZoomWidgetData")]
	public class UIDeployZoomWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIDeployZoomWidget";

		public UIDeployZoomWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

