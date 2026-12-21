using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "WaterPhysicsBodyData")]
	public class WaterPhysicsBody : PhysicsBody
	{
		public new dynamic Data => data;
		public override string DisplayName => "WaterPhysicsBody";
		public override dynamic Realm => Data.Realm;

		public WaterPhysicsBody(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

