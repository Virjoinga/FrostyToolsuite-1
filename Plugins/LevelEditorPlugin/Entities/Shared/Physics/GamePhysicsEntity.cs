using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "GamePhysicsEntityData")]
	public class GamePhysicsEntity : GameComponentEntity
	{
		public new dynamic Data => data;

		public GamePhysicsEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

