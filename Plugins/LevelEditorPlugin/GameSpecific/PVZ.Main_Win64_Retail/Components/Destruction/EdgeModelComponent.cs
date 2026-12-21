using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "EdgeModelComponentData")]
	public class EdgeModelComponent : DestructionEdgeModelComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "EdgeModelComponent";

		public EdgeModelComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

