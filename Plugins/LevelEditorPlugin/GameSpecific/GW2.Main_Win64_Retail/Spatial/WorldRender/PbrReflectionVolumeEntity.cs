using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PbrReflectionVolumeEntityData")]
	public class PbrReflectionVolumeEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public PbrReflectionVolumeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

