using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "EmitterExclusionVolumeData")]
	public class EmitterExclusionVolume : OBB
	{
		public new dynamic Data => data;
		public override string DisplayName => "EmitterExclusionVolume";

		public EmitterExclusionVolume(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

