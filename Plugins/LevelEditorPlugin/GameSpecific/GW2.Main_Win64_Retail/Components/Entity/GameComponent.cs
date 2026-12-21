using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "GameComponentData")]
	public class GameComponent : Component
	{
		public new dynamic Data => data;
		public override string DisplayName => "GameComponent";

		public GameComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

