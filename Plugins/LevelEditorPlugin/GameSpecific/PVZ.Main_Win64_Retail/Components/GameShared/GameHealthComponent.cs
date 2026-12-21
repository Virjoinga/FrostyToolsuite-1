using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "GameHealthComponentData")]
	public class GameHealthComponent : HealthComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "GameHealthComponent";

		public GameHealthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

