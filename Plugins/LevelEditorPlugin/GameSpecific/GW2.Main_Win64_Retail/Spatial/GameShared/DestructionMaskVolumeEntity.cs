using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DestructionMaskVolumeEntityData")]
	public class DestructionMaskVolumeEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public DestructionMaskVolumeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

