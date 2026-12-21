using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DecalVolumeEntityData")]
	public class DecalVolumeEntity : RenderVolumeEntity
	{
		public new dynamic Data => data;

		public DecalVolumeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

