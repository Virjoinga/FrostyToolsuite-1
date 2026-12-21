using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PlayerGateEntityData")]
	public class PlayerGateEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlayerGate";

		public PlayerGateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

