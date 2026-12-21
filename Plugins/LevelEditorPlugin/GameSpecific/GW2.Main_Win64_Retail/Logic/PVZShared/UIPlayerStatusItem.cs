using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIPlayerStatusItemData")]
	public class UIPlayerStatusItem : PVZUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPlayerStatusItem";

		public UIPlayerStatusItem(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

