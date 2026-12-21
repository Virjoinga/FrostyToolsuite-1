using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true)]
	[EntityBinding(DataType = "Vec3SplitterEntityData")]
	public class Vec3SplitterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Vec3Splitter";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("In", Direction.In, EbxHelper.GetType("Vec3")),
				new ConnectionDesc("X", Direction.Out, typeof(float)),
				new ConnectionDesc("Y", Direction.Out, typeof(float)),
				new ConnectionDesc("Z", Direction.Out, typeof(float))
			};
		}

		public Vec3SplitterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
