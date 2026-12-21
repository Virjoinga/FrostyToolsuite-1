using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "OutdoorLightComponentData")]
	public class OutdoorLightComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "OutdoorLightComponent";

		public OutdoorLightComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

