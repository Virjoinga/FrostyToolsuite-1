using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RepulsorControllerEntityData")]
	public class RepulsorControllerEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public RepulsorControllerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

