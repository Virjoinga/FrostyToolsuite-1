using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICommanderAssetStatusWidgetData")]
	public class UICommanderAssetStatusWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICommanderAssetStatusWidget";

		public UICommanderAssetStatusWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

