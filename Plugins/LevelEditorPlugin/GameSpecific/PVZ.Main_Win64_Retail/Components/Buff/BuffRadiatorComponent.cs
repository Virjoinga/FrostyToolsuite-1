using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BuffRadiatorComponentData")]
	public class BuffRadiatorComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "BuffRadiatorComponent";

		public BuffRadiatorComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

