using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DamageModifierComponentData")]
	public class DamageModifierComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "DamageModifierComponent";

		public DamageModifierComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

