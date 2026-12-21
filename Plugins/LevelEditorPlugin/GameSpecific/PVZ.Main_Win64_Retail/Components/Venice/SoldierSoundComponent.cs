using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoldierSoundComponentData")]
	public class SoldierSoundComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoldierSoundComponent";

		public SoldierSoundComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

