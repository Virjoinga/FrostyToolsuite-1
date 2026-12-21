using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "EdgeModelComponentData")]
	public class EdgeModelComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "EdgeModelComponent";

		public EdgeModelComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

