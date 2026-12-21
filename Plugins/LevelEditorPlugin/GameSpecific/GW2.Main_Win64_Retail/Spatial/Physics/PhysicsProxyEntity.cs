using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicsProxyEntityData")]
	public class PhysicsProxyEntity : ComponentEntity
	{
		public new dynamic Data => data;
		public override dynamic Realm => Data.Realm;

		public PhysicsProxyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

