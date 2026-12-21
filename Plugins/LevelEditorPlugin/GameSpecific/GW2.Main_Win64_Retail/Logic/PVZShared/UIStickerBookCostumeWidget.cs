using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIStickerBookCostumeWidgetData")]
	public class UIStickerBookCostumeWidget : PVZUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIStickerBookCostumeWidget";

		public UIStickerBookCostumeWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

