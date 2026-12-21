using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "GameSplineData")]
	public class GameSpline : CustomSpline
	{
		public new dynamic Data => data;
		public override string DisplayName => "GameSpline";

		public GameSpline(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

