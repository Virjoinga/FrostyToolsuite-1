using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterSoundComponentData")]
	public class PVZCharacterSoundComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCharacterSoundComponent";

		public PVZCharacterSoundComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

