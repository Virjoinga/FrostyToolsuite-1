using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PlayerEntryComponentData")]
	public class PlayerEntryComponent : EntryComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlayerEntryComponent";

		public PlayerEntryComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

