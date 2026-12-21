using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicsDrivenComponentData")]
	public class PhysicsDrivenComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicsDrivenComponent";

		public PhysicsDrivenComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

