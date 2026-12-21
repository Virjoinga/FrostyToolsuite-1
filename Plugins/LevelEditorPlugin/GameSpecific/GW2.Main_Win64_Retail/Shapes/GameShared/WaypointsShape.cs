using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "WaypointsShapeData")]
	public class WaypointsShape : VectorShape
	{
		public new dynamic Data => data;
		public override string DisplayName => "WaypointsShape";

		public WaypointsShape(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

