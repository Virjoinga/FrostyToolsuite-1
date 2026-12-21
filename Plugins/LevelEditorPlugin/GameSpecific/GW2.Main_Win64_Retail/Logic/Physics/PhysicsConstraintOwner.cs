using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicsConstraintOwnerData")]
	public class PhysicsConstraintOwner : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicsConstraintOwner";

		public PhysicsConstraintOwner(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

