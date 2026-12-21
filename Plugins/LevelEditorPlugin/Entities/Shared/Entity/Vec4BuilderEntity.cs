using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true)]
	[EntityBinding(DataType = "Vec4BuilderEntityData")]
	public class Vec4BuilderEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Vec4Builder";
		public override dynamic Realm => Data.Realm;
        public override IEnumerable<ConnectionDesc> Properties
        {
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("X", Direction.In),
				new ConnectionDesc("Y", Direction.In),
				new ConnectionDesc("Z", Direction.In),
				new ConnectionDesc("W", Direction.In),
				new ConnectionDesc("Out", Direction.Out)
			};
        }

        public Vec4BuilderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
