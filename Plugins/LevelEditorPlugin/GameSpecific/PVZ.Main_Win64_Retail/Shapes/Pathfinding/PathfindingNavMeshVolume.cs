using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PathfindingNavMeshVolumeData")]
	public class PathfindingNavMeshVolume : OBB
	{
		public new dynamic Data => data;
		public override string DisplayName => "PathfindingNavMeshVolume";

		public PathfindingNavMeshVolume(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

