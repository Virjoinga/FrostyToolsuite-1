using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoldierPhysicsComponentData")]
	public class SoldierPhysicsComponent : CharacterMasterPhysicsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoldierPhysicsComponent";

		public SoldierPhysicsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

