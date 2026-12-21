using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BaseWaveSpawnEntityData")]
	public class BaseWaveSpawnEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BaseWaveSpawn";

		public BaseWaveSpawnEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

