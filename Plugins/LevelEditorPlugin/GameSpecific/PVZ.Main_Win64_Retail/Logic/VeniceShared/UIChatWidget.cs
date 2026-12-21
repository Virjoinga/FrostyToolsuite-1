using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIChatWidgetData")]
	public class UIChatWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIChatWidget";

		public UIChatWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

