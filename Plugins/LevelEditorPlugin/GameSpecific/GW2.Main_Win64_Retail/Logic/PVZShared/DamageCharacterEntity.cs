using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DamageCharacterEntityData")]
	public class DamageCharacterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DamageCharacter";
		public override dynamic Realm => Data.Realm;

		public DamageCharacterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

