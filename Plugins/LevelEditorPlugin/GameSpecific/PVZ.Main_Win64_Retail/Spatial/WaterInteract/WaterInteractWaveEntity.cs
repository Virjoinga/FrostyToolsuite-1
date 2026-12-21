using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WaterInteractWaveEntityData")]
	public class WaterInteractWaveEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public WaterInteractWaveEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

