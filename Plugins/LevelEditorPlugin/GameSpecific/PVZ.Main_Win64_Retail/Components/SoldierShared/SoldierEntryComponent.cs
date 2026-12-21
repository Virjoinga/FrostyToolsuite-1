using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoldierEntryComponentData")]
	public class SoldierEntryComponent : CharacterEntryComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoldierEntryComponent";

		public SoldierEntryComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

