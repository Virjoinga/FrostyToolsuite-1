using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicsBallAndSocketConstraintInitialStanceData")]
	public class PhysicsBallAndSocketConstraintInitialStance : PhysicsConstraintInitialStance
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicsBallAndSocketConstraintInitialStance";

		public PhysicsBallAndSocketConstraintInitialStance(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

