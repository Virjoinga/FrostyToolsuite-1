using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PointOfInterestData")]
	public class PointOfInterest : SpatialEntity
	{
		public new dynamic Data => data;

		public PointOfInterest(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

