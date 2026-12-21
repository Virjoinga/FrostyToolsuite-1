using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PointOfInterestComponentData")]
	public class PointOfInterestComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PointOfInterestComponent";

		public PointOfInterestComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

