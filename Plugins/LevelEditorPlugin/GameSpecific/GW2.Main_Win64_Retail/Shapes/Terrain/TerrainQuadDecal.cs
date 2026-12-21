using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TerrainQuadDecalData")]
	public class TerrainQuadDecal : VisualVectorShape
	{
		public new dynamic Data => data;
		public override string DisplayName => "TerrainQuadDecal";

		public TerrainQuadDecal(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

