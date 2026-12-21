using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CoopWaveSpawnEntityData")]
	public class CoopWaveSpawnEntity : BaseWaveSpawnEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CoopWaveSpawn";

		public CoopWaveSpawnEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

