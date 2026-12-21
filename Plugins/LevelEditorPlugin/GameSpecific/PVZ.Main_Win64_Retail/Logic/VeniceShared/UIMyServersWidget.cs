using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIMyServersWidgetData")]
	public class UIMyServersWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIMyServersWidget";

		public UIMyServersWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

