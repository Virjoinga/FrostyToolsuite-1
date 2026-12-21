using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "LakeData")]
	public class Lake : VisualVectorShape
	{
		public new dynamic Data => data;
		public override string DisplayName => "Lake";

		public Lake(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

