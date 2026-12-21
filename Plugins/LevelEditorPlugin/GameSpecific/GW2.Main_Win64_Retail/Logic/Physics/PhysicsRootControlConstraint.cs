using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicsRootControlConstraintData")]
	public class PhysicsRootControlConstraint : PhysicsConstraint
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicsRootControlConstraint";
		public override dynamic Realm => Data.Realm;

		public PhysicsRootControlConstraint(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

