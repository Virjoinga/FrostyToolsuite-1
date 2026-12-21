using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZEntityInteractionComponentData")]
	public class PVZEntityInteractionComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZEntityInteractionComponent";

		public PVZEntityInteractionComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

