using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PLMStoreGameStateData")]
	public class PLMStoreGameState : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PLMStoreGameState";
		public override dynamic Realm => Data.Realm;

		public PLMStoreGameState(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

