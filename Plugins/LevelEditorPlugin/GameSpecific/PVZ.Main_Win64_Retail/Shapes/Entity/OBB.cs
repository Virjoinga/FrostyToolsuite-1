using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "OBBData")]
	public class OBB : BaseShape
	{
		public new dynamic Data => data;
		public override string DisplayName => "OBB";

		public OBB(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

