using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PlayerLookAtEntityData")]
	public class PlayerLookAtEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlayerLookAt";

		public PlayerLookAtEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

