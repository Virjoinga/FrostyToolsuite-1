using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicsHingeConstraintData")]
	public class PhysicsHingeConstraint : PhysicsConstraint
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicsHingeConstraint";
		public override dynamic Realm => Data.Realm;

		public PhysicsHingeConstraint(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

