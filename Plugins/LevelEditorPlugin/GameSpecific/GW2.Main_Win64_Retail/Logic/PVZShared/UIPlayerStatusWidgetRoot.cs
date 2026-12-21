using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIPlayerStatusWidgetRootData")]
	public class UIPlayerStatusWidgetRoot : PVZUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPlayerStatusWidgetRoot";

		public UIPlayerStatusWidgetRoot(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

