using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CharacterAnimationEntityData")]
	public class CharacterAnimationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterAnimation";

		public CharacterAnimationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

