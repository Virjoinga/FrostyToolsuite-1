using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "WaterHeightEntityData")]
	public class WaterHeightEntity : SpatialEntity
	{
		public new dynamic Data => data;
		public override dynamic Realm => Data.Realm;

		public WaterHeightEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

