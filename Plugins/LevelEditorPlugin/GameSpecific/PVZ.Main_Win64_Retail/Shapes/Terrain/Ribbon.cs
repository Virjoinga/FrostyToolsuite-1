using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "RibbonData")]
	public class Ribbon : VisualVectorShape
	{
		public new dynamic Data => data;
		public override string DisplayName => "Ribbon";

		public Ribbon(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

