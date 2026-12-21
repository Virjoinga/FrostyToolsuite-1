using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DamageEffectComponentData")]
	public class DamageEffectComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "DamageEffectComponent";

		public DamageEffectComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

