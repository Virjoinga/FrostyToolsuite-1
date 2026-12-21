using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "GroupRigidBodyData")]
	public class GroupRigidBody : RigidBody
	{
		public new dynamic Data => data;
		public override string DisplayName => "GroupRigidBody";
		public override dynamic Realm => Data.Realm;

		public GroupRigidBody(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

