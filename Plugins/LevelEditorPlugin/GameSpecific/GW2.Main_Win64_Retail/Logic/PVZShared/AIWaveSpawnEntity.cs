using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AIWaveSpawnEntityData")]
	public class AIWaveSpawnEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIWaveSpawn";

		public AIWaveSpawnEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

