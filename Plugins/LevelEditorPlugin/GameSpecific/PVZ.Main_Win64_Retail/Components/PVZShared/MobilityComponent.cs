using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "MobilityComponentData")]
	public class MobilityComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "MobilityComponent";

		public MobilityComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

