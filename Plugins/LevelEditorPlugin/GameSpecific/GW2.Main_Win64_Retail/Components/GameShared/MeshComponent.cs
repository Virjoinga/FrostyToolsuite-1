using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "MeshComponentData")]
	public class MeshComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "MeshComponent";

		public MeshComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

