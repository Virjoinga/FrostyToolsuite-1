using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WarpingComponentData")]
	public class WarpingComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "WarpingComponent";

		public WarpingComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

