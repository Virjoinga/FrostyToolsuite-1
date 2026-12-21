using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AIDestructibleSpawnEntityData")]
	public class AIDestructibleSpawnEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIDestructibleSpawn";

		public AIDestructibleSpawnEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

