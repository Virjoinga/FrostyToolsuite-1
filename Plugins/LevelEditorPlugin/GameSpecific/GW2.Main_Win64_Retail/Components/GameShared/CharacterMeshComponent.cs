using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CharacterMeshComponentData")]
	public class CharacterMeshComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterMeshComponent";

		public CharacterMeshComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

