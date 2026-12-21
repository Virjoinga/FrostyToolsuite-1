using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZSpottingTargetComponentData")]
	public class PVZSpottingTargetComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZSpottingTargetComponent";

		public PVZSpottingTargetComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

