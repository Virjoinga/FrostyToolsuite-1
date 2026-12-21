using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VolumeVectorShapeData")]
	public class VolumeVectorShape : VectorShape
	{
		public new dynamic Data => data;
		public override string DisplayName => "VolumeVectorShape";

		public VolumeVectorShape(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

