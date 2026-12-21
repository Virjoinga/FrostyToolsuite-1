using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "EmitterExclusionVolumeData")]
	public class EmitterExclusionVolume : SpatialEntity
	{
		public new dynamic Data => data;

		public EmitterExclusionVolume(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

