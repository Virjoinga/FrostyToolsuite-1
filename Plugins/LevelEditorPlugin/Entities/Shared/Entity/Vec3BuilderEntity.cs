using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true)]
	[EntityBinding(DataType = "Vec3BuilderEntityData")]
	public class Vec3BuilderEntity : LogicEntity
	{
		protected readonly int Property_X = Frosty.Hash.Fnv1.HashString("X");
		protected readonly int Property_Y = Frosty.Hash.Fnv1.HashString("Y");
		protected readonly int Property_Z = Frosty.Hash.Fnv1.HashString("Z");
		protected readonly int Property_Out = Frosty.Hash.Fnv1.HashString("Out");

		public new dynamic Data => data;
		public override string DisplayName => "Vec3Builder";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("X", Direction.In, typeof(float)),
				new ConnectionDesc("Y", Direction.In, typeof(float)),
				new ConnectionDesc("Z", Direction.In, typeof(float)),
				new ConnectionDesc("Out", Direction.Out, EbxHelper.GetType("Vec3"))
			};
		}

		protected Property<float> xProperty;
		protected Property<float> yProperty;
		protected Property<float> zProperty;
		protected Property<dynamic> outProperty;

		public Vec3BuilderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			SetFlags(EntityFlags.HasLogic);
			xProperty = new Property<float>(this, Property_X, 0.0f);
			yProperty = new Property<float>(this, Property_Y, 0.0f);
			zProperty = new Property<float>(this, Property_Z, 0.0f);
			outProperty = new Property<dynamic>(this, Property_Out).WithEbxType("Vec3");
		}

        public override void OnPropertyChanged(int propertyHash)
        {
			if (propertyHash == xProperty.NameHash || propertyHash == yProperty.NameHash || propertyHash == zProperty.NameHash)
			{
				outProperty.Value = EbxHelper.Create("Vec3", o0 =>
				{
				    o0.x = xProperty.Value;
				    o0.y = yProperty.Value;
				    o0.z = zProperty.Value;
				});
				return;
			}

            base.OnPropertyChanged(propertyHash);
        }
    }
}
