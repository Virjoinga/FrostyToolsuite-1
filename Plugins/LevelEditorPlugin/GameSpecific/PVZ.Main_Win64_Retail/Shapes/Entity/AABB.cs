using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AABBData")]
	public class AABB : BaseShape
	{
		public new dynamic Data => data;
		public override string DisplayName => "AABB";

		public AABB(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

