using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIStickerBookEntityData")]
	public class UIStickerBookEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIStickerBook";

		public UIStickerBookEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

