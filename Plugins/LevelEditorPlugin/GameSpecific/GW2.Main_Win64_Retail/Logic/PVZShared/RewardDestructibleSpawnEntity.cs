using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RewardDestructibleSpawnEntityData")]
	public class RewardDestructibleSpawnEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "RewardDestructibleSpawn";

		public RewardDestructibleSpawnEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

