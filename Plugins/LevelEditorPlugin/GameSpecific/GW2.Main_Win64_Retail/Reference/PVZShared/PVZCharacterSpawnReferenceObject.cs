using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterSpawnReferenceObjectData")]
	public class PVZCharacterSpawnReferenceObject : CharacterSpawnReferenceObject
	{
		public new dynamic Data => data;

		public PVZCharacterSpawnReferenceObject(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

