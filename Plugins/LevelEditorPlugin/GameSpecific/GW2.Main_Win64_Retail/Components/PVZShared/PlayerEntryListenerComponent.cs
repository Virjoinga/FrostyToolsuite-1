using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PlayerEntryListenerComponentData")]
	public class PlayerEntryListenerComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlayerEntryListenerComponent";

		public PlayerEntryListenerComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

