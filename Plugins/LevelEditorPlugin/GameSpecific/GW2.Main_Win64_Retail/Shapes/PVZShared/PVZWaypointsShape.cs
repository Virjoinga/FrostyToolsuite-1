using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZWaypointsShapeData")]
	public class PVZWaypointsShape : WaypointsShape
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZWaypointsShape";

		public PVZWaypointsShape(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

