using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIPitchLadderWidgetData")]
	public class UIPitchLadderWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPitchLadderWidget";

		public UIPitchLadderWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

