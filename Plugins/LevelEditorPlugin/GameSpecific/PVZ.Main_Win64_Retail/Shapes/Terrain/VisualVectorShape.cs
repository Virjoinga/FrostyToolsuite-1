using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VisualVectorShapeData")]
	public class VisualVectorShape : VectorShape
	{
		public new dynamic Data => data;
		public override string DisplayName => "VisualVectorShape";

		public VisualVectorShape(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

