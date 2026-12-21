using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "MaskVolumeEntityData")]
	public class MaskVolumeEntity : RenderVolumeEntity
	{
		public new dynamic Data => data;

		public MaskVolumeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

