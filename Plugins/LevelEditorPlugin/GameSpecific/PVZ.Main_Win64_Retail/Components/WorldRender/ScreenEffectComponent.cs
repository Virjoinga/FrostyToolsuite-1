using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ScreenEffectComponentData")]
	public class ScreenEffectComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ScreenEffectComponent";

		public ScreenEffectComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

