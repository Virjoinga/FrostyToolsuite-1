using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CharacterEntityRenderComponentData")]
	public class CharacterEntityRenderComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterEntityRenderComponent";

		public CharacterEntityRenderComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

