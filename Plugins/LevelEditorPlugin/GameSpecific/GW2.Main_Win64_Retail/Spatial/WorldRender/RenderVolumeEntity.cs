using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RenderVolumeEntityData")]
	public class RenderVolumeEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public RenderVolumeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

