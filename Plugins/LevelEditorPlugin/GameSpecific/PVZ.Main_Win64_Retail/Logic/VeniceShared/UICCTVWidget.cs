using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICCTVWidgetData")]
	public class UICCTVWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICCTVWidget";

		public UICCTVWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

