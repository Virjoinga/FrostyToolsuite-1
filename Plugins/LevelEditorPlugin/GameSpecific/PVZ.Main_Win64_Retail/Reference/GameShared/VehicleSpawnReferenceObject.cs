using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VehicleSpawnReferenceObjectData")]
	public class VehicleSpawnReferenceObject : SpawnReferenceObject
	{
		public new dynamic Data => data;

		public VehicleSpawnReferenceObject(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

