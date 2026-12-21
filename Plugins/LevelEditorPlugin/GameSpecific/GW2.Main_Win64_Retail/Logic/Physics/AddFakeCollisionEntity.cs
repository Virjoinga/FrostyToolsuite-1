using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AddFakeCollisionEntityData")]
	public class AddFakeCollisionEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AddFakeCollision";
		public override dynamic Realm => Data.Realm;

		public AddFakeCollisionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

