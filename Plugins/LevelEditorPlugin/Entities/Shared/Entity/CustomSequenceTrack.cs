using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "CustomSequenceTrackData")]
	public class CustomSequenceTrack : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CustomSequenceTrack";

		public CustomSequenceTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

