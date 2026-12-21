using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICalibrateTVScreenWidgetData")]
	public class UICalibrateTVScreenWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICalibrateTVScreenWidget";

		public UICalibrateTVScreenWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

