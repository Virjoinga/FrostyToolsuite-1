using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WingComponentData")]
	public class WingComponent : BoneComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "WingComponent";

		public WingComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

