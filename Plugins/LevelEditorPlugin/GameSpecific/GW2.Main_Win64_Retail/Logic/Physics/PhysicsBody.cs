using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicsBodyData")]
	public class PhysicsBody : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicsBody";
		public override dynamic Realm => Data.Realm;

		public PhysicsBody(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

