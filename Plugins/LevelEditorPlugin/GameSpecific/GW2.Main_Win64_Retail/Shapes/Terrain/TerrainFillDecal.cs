using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TerrainFillDecalData")]
	public class TerrainFillDecal : VisualVectorShape
	{
		public new dynamic Data => data;
		public override string DisplayName => "TerrainFillDecal";

		public TerrainFillDecal(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

