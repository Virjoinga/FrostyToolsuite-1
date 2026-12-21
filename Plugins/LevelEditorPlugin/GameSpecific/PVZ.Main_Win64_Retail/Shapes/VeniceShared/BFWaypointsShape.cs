using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BFWaypointsShapeData")]
	public class BFWaypointsShape : WaypointsShape
	{
		public new dynamic Data => data;
		public override string DisplayName => "BFWaypointsShape";

		public BFWaypointsShape(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

