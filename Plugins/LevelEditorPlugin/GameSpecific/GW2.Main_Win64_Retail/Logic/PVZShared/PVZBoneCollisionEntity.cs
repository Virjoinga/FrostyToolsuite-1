using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZBoneCollisionEntityData")]
	public class PVZBoneCollisionEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZBoneCollision";
		public override dynamic Realm => Data.Realm;

		public PVZBoneCollisionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

