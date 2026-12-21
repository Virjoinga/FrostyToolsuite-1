using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PlayAnimationVisualizerEntityData")]
	public class PlayAnimationVisualizerEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public PlayAnimationVisualizerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

