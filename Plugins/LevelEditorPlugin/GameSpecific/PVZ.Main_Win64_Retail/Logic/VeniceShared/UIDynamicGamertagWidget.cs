using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIDynamicGamertagWidgetData")]
	public class UIDynamicGamertagWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIDynamicGamertagWidget";

		public UIDynamicGamertagWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

