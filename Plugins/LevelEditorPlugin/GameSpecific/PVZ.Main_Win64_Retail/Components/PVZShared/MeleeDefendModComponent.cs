using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "MeleeDefendModComponentData")]
	public class MeleeDefendModComponent : ModsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "MeleeDefendModComponent";

		public MeleeDefendModComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

