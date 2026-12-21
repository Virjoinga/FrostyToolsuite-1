using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "WaterDepthEntityData")]
	public class WaterDepthEntity : SpatialEntity
	{
		public new dynamic Data => data;
		public override dynamic Realm => Data.Realm;

		public WaterDepthEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

