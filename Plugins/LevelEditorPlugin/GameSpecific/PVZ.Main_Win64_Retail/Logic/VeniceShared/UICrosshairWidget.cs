using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICrosshairWidgetData")]
	public class UICrosshairWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICrosshairWidget";

		public UICrosshairWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

