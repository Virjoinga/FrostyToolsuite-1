using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIPauseTransitionWidgetData")]
	public class UIPauseTransitionWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPauseTransitionWidget";

		public UIPauseTransitionWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

