using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "LocalWindForceSamplerEntityData")]
	public class LocalWindForceSamplerEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public LocalWindForceSamplerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

