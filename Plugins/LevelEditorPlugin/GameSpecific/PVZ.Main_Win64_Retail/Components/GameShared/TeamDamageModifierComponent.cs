using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TeamDamageModifierComponentData")]
	public class TeamDamageModifierComponent : DamageModifierComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "TeamDamageModifierComponent";

		public TeamDamageModifierComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

