using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PlayerTakeOverTriggerEntityData")]
	public class PlayerTakeOverTriggerEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public PlayerTakeOverTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

