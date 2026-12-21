using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VideoRecorderEntityData")]
	public class VideoRecorderEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "VideoRecorder";

		public VideoRecorderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

