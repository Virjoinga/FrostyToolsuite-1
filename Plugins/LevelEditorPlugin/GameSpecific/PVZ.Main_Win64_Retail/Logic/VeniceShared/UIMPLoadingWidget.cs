using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIMPLoadingWidgetData")]
	public class UIMPLoadingWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIMPLoadingWidget";

		public UIMPLoadingWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

