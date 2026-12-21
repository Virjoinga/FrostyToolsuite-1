using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TerrainPhysicsBodyData")]
	public class TerrainPhysicsBody : PhysicsBody
	{
		public new dynamic Data => data;
		public override string DisplayName => "TerrainPhysicsBody";
		public override dynamic Realm => Data.Realm;

		public TerrainPhysicsBody(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

