using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterScalingComponentData")]
	public class PVZCharacterScalingComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCharacterScalingComponent";

		public PVZCharacterScalingComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

