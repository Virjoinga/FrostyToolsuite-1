using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "LocalWindForceConeComponentData")]
	public class LocalWindForceConeComponent : LocalWindForceComponentBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "LocalWindForceConeComponent";

		public LocalWindForceConeComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

