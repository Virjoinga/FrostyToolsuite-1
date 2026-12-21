using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ProductInfoEntityData")]
	public class ProductInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ProductInfo";

		public ProductInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

