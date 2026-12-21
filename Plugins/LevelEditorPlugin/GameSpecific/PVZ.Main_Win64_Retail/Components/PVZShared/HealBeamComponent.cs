using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "HealBeamComponentData")]
	public class HealBeamComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "HealBeamComponent";

		public HealBeamComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

