using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "RigidBodyData")]
	public class RigidBody : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "RigidBody";

		public RigidBody(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

