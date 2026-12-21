using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ClientThirdPartyPromotionsEntityData")]
	public class ClientThirdPartyPromotionsEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClientThirdPartyPromotions";

		public ClientThirdPartyPromotionsEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

