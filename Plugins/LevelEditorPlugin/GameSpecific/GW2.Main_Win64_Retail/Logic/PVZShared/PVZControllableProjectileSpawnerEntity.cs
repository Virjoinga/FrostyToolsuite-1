using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZControllableProjectileSpawnerEntityData")]
	public class PVZControllableProjectileSpawnerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZControllableProjectileSpawner";
		public override dynamic Realm => Data.Realm;

		public PVZControllableProjectileSpawnerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

