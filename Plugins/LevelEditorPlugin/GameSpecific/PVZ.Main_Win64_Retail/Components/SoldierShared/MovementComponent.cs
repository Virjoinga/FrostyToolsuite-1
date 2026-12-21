using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "MovementComponentData")]
	public class MovementComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "MovementComponent";

		public MovementComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

