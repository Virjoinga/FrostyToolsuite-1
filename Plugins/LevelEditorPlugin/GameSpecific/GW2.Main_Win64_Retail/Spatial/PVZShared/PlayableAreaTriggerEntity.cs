using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PlayableAreaTriggerEntityData")]
	public class PlayableAreaTriggerEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public PlayableAreaTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

