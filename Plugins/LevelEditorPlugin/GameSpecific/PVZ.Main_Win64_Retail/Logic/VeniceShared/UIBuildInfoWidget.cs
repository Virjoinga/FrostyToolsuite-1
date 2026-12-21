using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBuildInfoWidgetData")]
	public class UIBuildInfoWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBuildInfoWidget";

		public UIBuildInfoWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

