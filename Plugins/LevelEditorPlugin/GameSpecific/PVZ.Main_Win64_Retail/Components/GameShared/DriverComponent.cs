using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DriverComponentData")]
	public class DriverComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "DriverComponent";

		public DriverComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

