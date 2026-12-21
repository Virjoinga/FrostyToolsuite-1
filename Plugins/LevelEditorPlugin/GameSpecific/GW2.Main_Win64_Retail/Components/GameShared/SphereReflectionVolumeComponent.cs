using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SphereReflectionVolumeComponentData")]
	public class SphereReflectionVolumeComponent : ReflectionVolumeComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SphereReflectionVolumeComponent";

		public SphereReflectionVolumeComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

