using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CharacterPhysicsBodyData")]
	public class CharacterPhysicsBody : PhysicsBody
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterPhysicsBody";
		public override dynamic Realm => Data.Realm;

		public CharacterPhysicsBody(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

