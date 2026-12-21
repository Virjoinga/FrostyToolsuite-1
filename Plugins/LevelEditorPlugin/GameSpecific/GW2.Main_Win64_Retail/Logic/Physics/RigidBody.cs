using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RigidBodyData")]
	public class RigidBody : PhysicsBody
	{
		public new dynamic Data => data;
		public override string DisplayName => "RigidBody";
		public override dynamic Realm => Data.Realm;

		public RigidBody(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

