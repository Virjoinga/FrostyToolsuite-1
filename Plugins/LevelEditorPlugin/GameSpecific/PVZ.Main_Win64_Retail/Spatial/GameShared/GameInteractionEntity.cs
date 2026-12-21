using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "GameInteractionEntityData")]
	public class GameInteractionEntity : InteractionEntity
	{
		public new dynamic Data => data;

		public GameInteractionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

