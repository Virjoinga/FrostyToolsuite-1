using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZAILocoComponentData")]
	public class PVZAILocoComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZAILocoComponent";

		public PVZAILocoComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

