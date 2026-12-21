using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ZoneVectorShapeData")]
	public class ZoneVectorShape : VectorShape
	{
		public new dynamic Data => data;
		public override string DisplayName => "ZoneVectorShape";

		public ZoneVectorShape(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

