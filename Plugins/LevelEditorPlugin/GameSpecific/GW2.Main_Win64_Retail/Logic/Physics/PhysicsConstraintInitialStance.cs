using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicsConstraintInitialStanceData")]
	public class PhysicsConstraintInitialStance : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicsConstraintInitialStance";

		public PhysicsConstraintInitialStance(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

