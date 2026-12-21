using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true)]
	[EntityBinding(DataType = "Vec2SplitterEntityData")]
	public class Vec2SplitterEntity : LogicEntity
	{
		protected readonly int Property_In = Frosty.Hash.Fnv1.HashString("In");
		protected readonly int Property_X = Frosty.Hash.Fnv1.HashString("X");
		protected readonly int Property_Y = Frosty.Hash.Fnv1.HashString("Y");

		public new dynamic Data => data;
		public override string DisplayName => "Vec2Splitter";
		public override dynamic Realm => Data.Realm;
        public override IEnumerable<ConnectionDesc> Properties
        {
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("In", Direction.In, EbxHelper.GetType("Vec2")),
				new ConnectionDesc("X", Direction.Out, typeof(float)),
				new ConnectionDesc("Y", Direction.Out, typeof(float))
			};
		}

		protected Property<dynamic> inProperty;
		protected Property<float> xProperty;
		protected Property<float> yProperty;

        public Vec2SplitterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			SetFlags(EntityFlags.HasLogic);
			inProperty = new Property<dynamic>(this, Property_In, EbxHelper.Create("Vec2")).WithEbxType("Vec2");
			xProperty = new Property<float>(this, Property_X);
			yProperty = new Property<float>(this, Property_Y);
		}

        public override void OnPropertyChanged(int propertyHash)
        {
			if (propertyHash == inProperty.NameHash)
			{
				xProperty.Value = inProperty.Value.x;
				yProperty.Value = inProperty.Value.y;
				return;
			}

            base.OnPropertyChanged(propertyHash);
        }
    }
}
