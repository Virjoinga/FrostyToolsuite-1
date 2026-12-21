using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIVoiceCommandsListWidgetData")]
	public class UIVoiceCommandsListWidget : UITextEntryListWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIVoiceCommandsListWidget";

		public UIVoiceCommandsListWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

