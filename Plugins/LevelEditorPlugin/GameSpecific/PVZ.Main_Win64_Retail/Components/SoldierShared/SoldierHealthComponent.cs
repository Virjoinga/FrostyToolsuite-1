using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoldierHealthComponentData")]
	public class SoldierHealthComponent : CharacterHealthComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoldierHealthComponent";

		public SoldierHealthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

