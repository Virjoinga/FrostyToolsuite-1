using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ChildComponentData")]
	public class ChildComponent : BoneComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ChildComponent";

		public ChildComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

