using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIPromoteCostumeEntityData")]
	public class UIPromoteCostumeEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPromoteCostume";

		public UIPromoteCostumeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

