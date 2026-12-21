using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DestructionVolumeComponentData")]
	public class DestructionVolumeComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "DestructionVolumeComponent";

		public DestructionVolumeComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

