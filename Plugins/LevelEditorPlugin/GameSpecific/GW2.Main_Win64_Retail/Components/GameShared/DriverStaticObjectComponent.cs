using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DriverStaticObjectComponentData")]
	public class DriverStaticObjectComponent : DriverComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "DriverStaticObjectComponent";

		public DriverStaticObjectComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

