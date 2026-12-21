using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PlayerLogoEntityData")]
	public class PlayerLogoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlayerLogo";

		public PlayerLogoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

