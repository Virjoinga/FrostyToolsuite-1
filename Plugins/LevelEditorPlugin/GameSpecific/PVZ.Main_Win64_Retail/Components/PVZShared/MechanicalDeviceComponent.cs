using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "MechanicalDeviceComponentData")]
	public class MechanicalDeviceComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "MechanicalDeviceComponent";

		public MechanicalDeviceComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

