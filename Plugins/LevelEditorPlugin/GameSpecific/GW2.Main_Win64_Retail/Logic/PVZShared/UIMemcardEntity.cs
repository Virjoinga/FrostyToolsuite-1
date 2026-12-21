using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIMemcardEntityData")]
	public class UIMemcardEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIMemcard";

		public UIMemcardEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

