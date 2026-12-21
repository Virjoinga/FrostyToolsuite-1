using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "LightProbeVolumeData")]
	public class LightProbeVolume : SpatialEntity
	{
		public new dynamic Data => data;

		public LightProbeVolume(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

