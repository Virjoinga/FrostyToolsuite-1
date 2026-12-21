using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "StaticWaterPhysicsBodyData")]
	public class StaticWaterPhysicsBody : WaterPhysicsBody
	{
		public new dynamic Data => data;
		public override string DisplayName => "StaticWaterPhysicsBody";
		public override dynamic Realm => Data.Realm;

		public StaticWaterPhysicsBody(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

