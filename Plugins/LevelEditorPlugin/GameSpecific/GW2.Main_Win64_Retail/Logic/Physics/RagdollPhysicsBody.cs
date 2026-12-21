using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RagdollPhysicsBodyData")]
	public class RagdollPhysicsBody : PhysicsBody
	{
		public new dynamic Data => data;
		public override string DisplayName => "RagdollPhysicsBody";
		public override dynamic Realm => Data.Realm;

		public RagdollPhysicsBody(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

