using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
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

