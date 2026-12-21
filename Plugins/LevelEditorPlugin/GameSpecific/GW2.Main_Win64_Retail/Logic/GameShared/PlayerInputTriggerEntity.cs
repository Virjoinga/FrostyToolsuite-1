using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PlayerInputTriggerEntityData")]
	public class PlayerInputTriggerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlayerInputTrigger";
		public override dynamic Realm => Data.Realm;

		public PlayerInputTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

