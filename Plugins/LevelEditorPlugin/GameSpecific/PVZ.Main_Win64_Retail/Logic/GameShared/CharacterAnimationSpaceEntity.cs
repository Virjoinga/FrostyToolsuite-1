using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CharacterAnimationSpaceEntityData")]
	public class CharacterAnimationSpaceEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterAnimationSpace";
		public override dynamic Realm => Data.Realm;

		public CharacterAnimationSpaceEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

