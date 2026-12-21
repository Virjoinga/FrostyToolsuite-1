using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIStickerBookCostumeHolderData")]
	public class UIStickerBookCostumeHolder : PVZUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIStickerBookCostumeHolder";

		public UIStickerBookCostumeHolder(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

