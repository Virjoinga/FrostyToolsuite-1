using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterEntityData")]
	public class PVZCharacterEntity : CharacterEntity
	{
		public new dynamic Data => data;

		public PVZCharacterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

