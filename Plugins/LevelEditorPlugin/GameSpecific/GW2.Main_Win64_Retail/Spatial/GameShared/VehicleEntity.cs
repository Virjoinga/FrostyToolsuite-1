using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "VehicleEntityData")]
	public class VehicleEntity : ControllableEntity
	{
		public new dynamic Data => data;

		public VehicleEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

