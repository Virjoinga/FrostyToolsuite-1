using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISoldierProgressionGridWidgetData")]
	public class UISoldierProgressionGridWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISoldierProgressionGridWidget";

		public UISoldierProgressionGridWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

