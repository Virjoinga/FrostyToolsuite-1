using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "EffectComponentData")]
	public class EffectComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "EffectComponent";

		public EffectComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

