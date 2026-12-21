using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VehicleEntryListenerComponentData")]
	public class VehicleEntryListenerComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "VehicleEntryListenerComponent";

		public VehicleEntryListenerComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

