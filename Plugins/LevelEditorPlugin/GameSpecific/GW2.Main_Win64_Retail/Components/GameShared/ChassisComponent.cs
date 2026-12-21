using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ChassisComponentData")]
	public class ChassisComponent : PartComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ChassisComponent";

		public ChassisComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

