using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UICoinzOfferEntityData")]
	public class UICoinzOfferEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICoinzOffer";

		public UICoinzOfferEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

