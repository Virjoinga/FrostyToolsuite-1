using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CharacterSpawnReferenceObjectData")]
	public class CharacterSpawnReferenceObject : SpawnReferenceObject
	{
		public new dynamic Data => data;

		public CharacterSpawnReferenceObject(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

