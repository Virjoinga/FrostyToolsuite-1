using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CharacterEntryComponentData")]
	public class CharacterEntryComponent : EntryComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterEntryComponent";

		public CharacterEntryComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

