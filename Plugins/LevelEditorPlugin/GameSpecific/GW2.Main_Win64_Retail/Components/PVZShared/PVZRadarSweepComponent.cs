using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZRadarSweepComponentData")]
	public class PVZRadarSweepComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZRadarSweepComponent";

		public PVZRadarSweepComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

