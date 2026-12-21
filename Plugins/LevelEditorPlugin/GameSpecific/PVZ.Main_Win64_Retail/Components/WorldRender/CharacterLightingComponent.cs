using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CharacterLightingComponentData")]
	public class CharacterLightingComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterLightingComponent";

		public CharacterLightingComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

