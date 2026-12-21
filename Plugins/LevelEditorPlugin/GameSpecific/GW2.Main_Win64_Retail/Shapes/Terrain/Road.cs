using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RoadData")]
	public class Road : Ribbon
	{
		public new dynamic Data => data;
		public override string DisplayName => "Road";

		public Road(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

