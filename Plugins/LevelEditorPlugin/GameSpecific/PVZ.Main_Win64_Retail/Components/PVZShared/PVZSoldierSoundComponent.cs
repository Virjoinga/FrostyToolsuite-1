using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZSoldierSoundComponentData")]
	public class PVZSoldierSoundComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZSoldierSoundComponent";

		public PVZSoldierSoundComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

