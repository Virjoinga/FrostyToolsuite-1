using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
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

