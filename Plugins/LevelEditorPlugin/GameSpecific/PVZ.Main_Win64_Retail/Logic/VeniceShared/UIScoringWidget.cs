using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIScoringWidgetData")]
	public class UIScoringWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIScoringWidget";

		public UIScoringWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

