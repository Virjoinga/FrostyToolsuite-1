using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BreakablePhysicsBodyData")]
	public class BreakablePhysicsBody : RigidBody
	{
		public new dynamic Data => data;
		public override string DisplayName => "BreakablePhysicsBody";
		public override dynamic Realm => Data.Realm;

		public BreakablePhysicsBody(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

