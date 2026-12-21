using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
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

