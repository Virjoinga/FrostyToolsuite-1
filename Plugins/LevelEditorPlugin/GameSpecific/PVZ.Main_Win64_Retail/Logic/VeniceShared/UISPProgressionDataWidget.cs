using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISPProgressionDataWidgetData")]
	public class UISPProgressionDataWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISPProgressionDataWidget";

		public UISPProgressionDataWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

