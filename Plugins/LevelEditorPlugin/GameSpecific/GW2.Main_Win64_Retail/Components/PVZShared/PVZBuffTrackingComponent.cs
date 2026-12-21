using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZBuffTrackingComponentData")]
	public class PVZBuffTrackingComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZBuffTrackingComponent";

		public PVZBuffTrackingComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

