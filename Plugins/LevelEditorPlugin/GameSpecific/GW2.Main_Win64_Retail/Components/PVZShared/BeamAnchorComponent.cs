using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BeamAnchorComponentData")]
	public class BeamAnchorComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "BeamAnchorComponent";

		public BeamAnchorComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

