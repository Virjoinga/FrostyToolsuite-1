using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "VectorShapeData")]
	public class VectorShape : BaseShape
	{
		public new dynamic Data => data;
		public override string DisplayName => "VectorShape";

		public VectorShape(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

