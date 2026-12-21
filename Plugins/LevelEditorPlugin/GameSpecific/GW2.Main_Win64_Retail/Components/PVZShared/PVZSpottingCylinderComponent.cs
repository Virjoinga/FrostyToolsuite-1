using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZSpottingCylinderComponentData")]
	public class PVZSpottingCylinderComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZSpottingCylinderComponent";

		public PVZSpottingCylinderComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

