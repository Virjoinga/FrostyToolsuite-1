using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WarpAnimationComponentData")]
	public class WarpAnimationComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "WarpAnimationComponent";

		public WarpAnimationComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

