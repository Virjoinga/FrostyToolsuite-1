using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "RadialTriggerEntityData")]
	public class RadialTriggerEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public RadialTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

