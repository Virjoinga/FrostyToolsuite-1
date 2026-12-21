using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ClientBlackMarketEntityData")]
	public class ClientBlackMarketEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClientBlackMarket";

		public ClientBlackMarketEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

