using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PvZCooldownOnMeleeDefendedComponentData")]
	public class PvZCooldownOnMeleeDefendedComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PvZCooldownOnMeleeDefendedComponent";

		public PvZCooldownOnMeleeDefendedComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

