using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AabbTriggerPhysicsBodyData")]
	public class AabbTriggerPhysicsBody : PhysicsBody
	{
		public new dynamic Data => data;
		public override string DisplayName => "AabbTriggerPhysicsBody";
		public override dynamic Realm => Data.Realm;

		public AabbTriggerPhysicsBody(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

