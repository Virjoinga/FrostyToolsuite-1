using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "FlapComponentData")]
	public class FlapComponent : BoneComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "FlapComponent";

		public FlapComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

