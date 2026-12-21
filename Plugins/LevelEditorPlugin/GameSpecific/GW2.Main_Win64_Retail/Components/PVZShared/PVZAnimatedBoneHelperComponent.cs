using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZAnimatedBoneHelperComponentData")]
	public class PVZAnimatedBoneHelperComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZAnimatedBoneHelperComponent";

		public PVZAnimatedBoneHelperComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

