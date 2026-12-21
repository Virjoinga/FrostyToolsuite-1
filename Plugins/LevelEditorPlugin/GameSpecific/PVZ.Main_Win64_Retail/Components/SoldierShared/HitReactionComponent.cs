using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "HitReactionComponentData")]
	public class HitReactionComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "HitReactionComponent";

		public HitReactionComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

