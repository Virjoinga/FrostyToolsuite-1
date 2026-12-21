using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISPProgressionWidgetData")]
	public class UISPProgressionWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISPProgressionWidget";

		public UISPProgressionWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

