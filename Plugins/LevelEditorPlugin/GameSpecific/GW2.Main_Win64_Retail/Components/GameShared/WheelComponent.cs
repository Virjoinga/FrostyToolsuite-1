using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "WheelComponentData")]
	public class WheelComponent : BoneComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "WheelComponent";

		public WheelComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

