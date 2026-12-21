using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TrackPlayerEntityData")]
	public class TrackPlayerEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public TrackPlayerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

