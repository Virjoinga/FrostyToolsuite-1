using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RagdollComponentData")]
	public class RagdollComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "RagdollComponent";

		public RagdollComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

