using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UITextEntryListWidgetData")]
	public class UITextEntryListWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UITextEntryListWidget";

		public UITextEntryListWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

