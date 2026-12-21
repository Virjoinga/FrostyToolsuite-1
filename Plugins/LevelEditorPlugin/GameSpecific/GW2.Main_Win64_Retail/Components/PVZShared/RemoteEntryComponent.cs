using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RemoteEntryComponentData")]
	public class RemoteEntryComponent : PVZVehicleEntryComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "RemoteEntryComponent";

		public RemoteEntryComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

