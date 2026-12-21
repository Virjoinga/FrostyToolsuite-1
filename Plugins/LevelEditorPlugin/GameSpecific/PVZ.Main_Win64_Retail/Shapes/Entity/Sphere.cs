using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using System.Numerics;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SphereData")]
	public class Sphere : BaseShape
	{
		public new dynamic Data => data;
		public override string DisplayName => "Sphere";

		public Sphere(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

