using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UICommerceEntityData")]
	public class UICommerceEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICommerce";

		public UICommerceEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

