using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RiverData")]
	public class River : Ribbon
	{
		public new dynamic Data => data;
		public override string DisplayName => "River";

		public River(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

