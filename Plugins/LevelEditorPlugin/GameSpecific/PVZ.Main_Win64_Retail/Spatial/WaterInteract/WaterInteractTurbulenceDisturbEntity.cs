using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WaterInteractTurbulenceDisturbEntityData")]
	public class WaterInteractTurbulenceDisturbEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public WaterInteractTurbulenceDisturbEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

