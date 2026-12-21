using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicsHingeConstraintInitialStanceData")]
	public class PhysicsHingeConstraintInitialStance : PhysicsConstraintInitialStance
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicsHingeConstraintInitialStance";

		public PhysicsHingeConstraintInitialStance(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

