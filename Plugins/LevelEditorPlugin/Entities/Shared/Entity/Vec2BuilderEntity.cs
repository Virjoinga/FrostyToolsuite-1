using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true)]
	[EntityBinding(DataType = "Vec2BuilderEntityData")]
	public class Vec2BuilderEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Vec2Builder";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("X", Direction.In),
				new ConnectionDesc("Y", Direction.In),
				new ConnectionDesc("Out", Direction.Out)
			};
		}

		public Vec2BuilderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
