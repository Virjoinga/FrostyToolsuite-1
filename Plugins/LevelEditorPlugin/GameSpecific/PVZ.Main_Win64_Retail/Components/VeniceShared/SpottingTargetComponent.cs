using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SpottingTargetComponentData")]
	public class SpottingTargetComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SpottingTargetComponent";

		public SpottingTargetComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

