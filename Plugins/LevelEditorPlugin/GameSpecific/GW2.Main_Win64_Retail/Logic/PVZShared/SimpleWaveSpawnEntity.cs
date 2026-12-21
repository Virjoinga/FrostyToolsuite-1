using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SimpleWaveSpawnEntityData")]
	public class SimpleWaveSpawnEntity : BaseWaveSpawnEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SimpleWaveSpawn";

		public SimpleWaveSpawnEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

