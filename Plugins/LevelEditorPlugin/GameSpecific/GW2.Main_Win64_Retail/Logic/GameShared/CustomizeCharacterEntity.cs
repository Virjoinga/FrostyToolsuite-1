using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CustomizeCharacterEntityData")]
	public class CustomizeCharacterEntity : CustomizeBaseEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CustomizeCharacter";
		public override dynamic Realm => Data.Realm;

		public CustomizeCharacterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

