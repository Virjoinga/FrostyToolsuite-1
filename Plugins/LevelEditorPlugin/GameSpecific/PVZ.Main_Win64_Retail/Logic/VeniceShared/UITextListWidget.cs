using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UITextListWidgetData")]
	public class UITextListWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UITextListWidget";

		public UITextListWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

