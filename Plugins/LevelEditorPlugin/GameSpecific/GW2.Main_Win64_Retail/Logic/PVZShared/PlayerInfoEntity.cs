using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PlayerInfoEntityData")]
	public class PlayerInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlayerInfo";

		public PlayerInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

