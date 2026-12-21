using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PhysicsRagdollContraintData")]
	public class PhysicsRagdollContraint : PhysicsConstraint
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicsRagdollContraint";
		public override dynamic Realm => Data.Realm;

		public PhysicsRagdollContraint(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

