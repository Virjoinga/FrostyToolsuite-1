using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WaveSpawnerEntityData")]
	public class WaveSpawnerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "WaveSpawner";

		public WaveSpawnerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

