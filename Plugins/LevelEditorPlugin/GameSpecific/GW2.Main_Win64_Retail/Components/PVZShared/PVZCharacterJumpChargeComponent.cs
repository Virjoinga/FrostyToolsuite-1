using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterJumpChargeComponentData")]
	public class PVZCharacterJumpChargeComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCharacterJumpChargeComponent";

		public PVZCharacterJumpChargeComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

