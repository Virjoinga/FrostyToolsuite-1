using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BoxReflectionVolumeComponentData")]
	public class BoxReflectionVolumeComponent : ReflectionVolumeComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "BoxReflectionVolumeComponent";

		public BoxReflectionVolumeComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

