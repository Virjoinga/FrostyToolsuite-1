using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicsRagdollConstraintInitialStanceData")]
	public class PhysicsRagdollConstraintInitialStance : PhysicsConstraintInitialStance
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicsRagdollConstraintInitialStance";

		public PhysicsRagdollConstraintInitialStance(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

