using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AntTrackData")]
	public class AntTrack : CustomSequenceTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "AntTrack";

		public AntTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

