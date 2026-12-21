using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BoneComponentData")]
	public class BoneComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "BoneComponent";

		public BoneComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

