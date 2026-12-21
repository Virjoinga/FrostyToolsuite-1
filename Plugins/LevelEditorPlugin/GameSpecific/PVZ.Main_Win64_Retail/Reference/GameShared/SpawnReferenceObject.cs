using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SpawnReferenceObjectData")]
	public class SpawnReferenceObject : ReferenceObject
	{
		public new dynamic Data => data;

		public SpawnReferenceObject(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

