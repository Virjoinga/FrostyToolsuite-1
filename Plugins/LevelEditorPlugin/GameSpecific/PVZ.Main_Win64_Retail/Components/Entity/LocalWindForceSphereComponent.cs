using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "LocalWindForceSphereComponentData")]
	public class LocalWindForceSphereComponent : LocalWindForceComponentBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "LocalWindForceSphereComponent";

		public LocalWindForceSphereComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

