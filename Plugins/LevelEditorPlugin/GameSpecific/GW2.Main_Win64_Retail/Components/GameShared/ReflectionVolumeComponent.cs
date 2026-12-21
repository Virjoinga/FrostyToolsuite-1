using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ReflectionVolumeComponentData")]
	public class ReflectionVolumeComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ReflectionVolumeComponent";

		public ReflectionVolumeComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

