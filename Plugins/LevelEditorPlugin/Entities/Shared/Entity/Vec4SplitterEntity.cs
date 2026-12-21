using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true)]
	[EntityBinding(DataType = "Vec4SplitterEntityData")]
	public class Vec4SplitterEntity : LogicEntity
	{
		protected readonly int Property_In = Frosty.Hash.Fnv1.HashString("In");
		protected readonly int Property_X = Frosty.Hash.Fnv1.HashString("X");
		protected readonly int Property_Y = Frosty.Hash.Fnv1.HashString("Y");
		protected readonly int Property_Z = Frosty.Hash.Fnv1.HashString("Z");
		protected readonly int Property_W = Frosty.Hash.Fnv1.HashString("W");

		public new dynamic Data => data;
		public override string DisplayName => "Vec4Splitter";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("In", Direction.In, EbxHelper.GetType("Vec4")),
				new ConnectionDesc("X", Direction.Out, typeof(float)),
				new ConnectionDesc("Y", Direction.Out, typeof(float)),
				new ConnectionDesc("Z", Direction.Out, typeof(float)),
				new ConnectionDesc("W", Direction.Out, typeof(float))
			};
		}

		protected Property<dynamic> inProperty;
		protected Property<float> xProperty;
		protected Property<float> yProperty;
		protected Property<float> zProperty;
		protected Property<float> wProperty;

		public Vec4SplitterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			SetFlags(EntityFlags.HasLogic);
			inProperty = new Property<dynamic>(this, Property_In, EbxHelper.Create("Vec4")).WithEbxType("Vec4");
			xProperty = new Property<float>(this, Property_X);
			yProperty = new Property<float>(this, Property_Y);
			zProperty = new Property<float>(this, Property_Z);
			wProperty = new Property<float>(this, Property_W);
		}

        public override void OnPropertyChanged(int propertyHash)
        {
			if (propertyHash == inProperty.NameHash)
			{
				dynamic vecValue = inProperty.Value;
				xProperty.Value = vecValue.x;
				yProperty.Value = vecValue.y;
				zProperty.Value = vecValue.z;
				wProperty.Value = vecValue.w;
				return;
			}

            base.OnPropertyChanged(propertyHash);
        }
    }
}
