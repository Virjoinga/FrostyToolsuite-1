using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PlayerFilterEntityData")]
	public class PlayerFilterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlayerFilter";
		public override dynamic Realm => Data.Realm;

		public PlayerFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

