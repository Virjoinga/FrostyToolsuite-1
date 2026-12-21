using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZDamageReceivedModifierComponentData")]
	public class PVZDamageReceivedModifierComponent : DamageModifierComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZDamageReceivedModifierComponent";

		public PVZDamageReceivedModifierComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

