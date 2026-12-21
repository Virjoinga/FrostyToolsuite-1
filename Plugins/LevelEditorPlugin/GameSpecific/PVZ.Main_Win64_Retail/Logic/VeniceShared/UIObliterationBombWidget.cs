using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIObliterationBombWidgetData")]
	public class UIObliterationBombWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIObliterationBombWidget";

		public UIObliterationBombWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

