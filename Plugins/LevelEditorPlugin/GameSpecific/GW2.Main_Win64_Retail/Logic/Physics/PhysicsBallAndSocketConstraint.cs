using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicsBallAndSocketConstraintData")]
	public class PhysicsBallAndSocketConstraint : PhysicsConstraint
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicsBallAndSocketConstraint";
		public override dynamic Realm => Data.Realm;

		public PhysicsBallAndSocketConstraint(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

