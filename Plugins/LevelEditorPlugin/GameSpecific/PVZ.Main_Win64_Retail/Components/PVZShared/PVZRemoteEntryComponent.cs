using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZRemoteEntryComponentData")]
	public class PVZRemoteEntryComponent : RemoteEntryComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZRemoteEntryComponent";

		public PVZRemoteEntryComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

