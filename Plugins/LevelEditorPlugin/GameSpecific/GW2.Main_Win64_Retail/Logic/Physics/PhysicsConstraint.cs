using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicsConstraintData")]
	public class PhysicsConstraint : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicsConstraint";
		public override dynamic Realm => Data.Realm;

		public PhysicsConstraint(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

