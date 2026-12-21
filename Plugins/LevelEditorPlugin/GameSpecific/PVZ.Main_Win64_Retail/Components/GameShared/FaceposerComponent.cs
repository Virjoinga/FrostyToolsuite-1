using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "FaceposerComponentData")]
	public class FaceposerComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "FaceposerComponent";

		public FaceposerComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

