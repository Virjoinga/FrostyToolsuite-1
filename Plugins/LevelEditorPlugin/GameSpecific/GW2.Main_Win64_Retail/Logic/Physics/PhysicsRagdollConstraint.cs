using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicsRagdollConstraintData")]
	public class PhysicsRagdollConstraint : PhysicsConstraint
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicsRagdollConstraint";
		public override dynamic Realm => Data.Realm;

		public PhysicsRagdollConstraint(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

