using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterWeaponsComponentData")]
	public class PVZCharacterWeaponsComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCharacterWeaponsComponent";

		public PVZCharacterWeaponsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

