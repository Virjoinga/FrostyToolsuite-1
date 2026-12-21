using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CharacterEntityData")]
	public class CharacterEntity : ControllableEntity
	{
		public new dynamic Data => data;

		public CharacterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

