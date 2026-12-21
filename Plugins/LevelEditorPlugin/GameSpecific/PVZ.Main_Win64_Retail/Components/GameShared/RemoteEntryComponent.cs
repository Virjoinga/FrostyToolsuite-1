using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "RemoteEntryComponentData")]
	public class RemoteEntryComponent : EntryComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "RemoteEntryComponent";

		public RemoteEntryComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

