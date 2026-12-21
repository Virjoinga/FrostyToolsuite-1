using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZSpottingComponentData")]
	public class PVZSpottingComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZSpottingComponent";

		public PVZSpottingComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

