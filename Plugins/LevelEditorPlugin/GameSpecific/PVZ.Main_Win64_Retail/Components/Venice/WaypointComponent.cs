using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WaypointComponentData")]
	public class WaypointComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "WaypointComponent";

		public WaypointComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

