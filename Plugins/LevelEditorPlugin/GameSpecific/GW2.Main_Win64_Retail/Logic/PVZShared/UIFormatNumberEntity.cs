using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIFormatNumberEntityData")]
	public class UIFormatNumberEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIFormatNumber";
		public override dynamic Realm => Data.Realm;

		public UIFormatNumberEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

