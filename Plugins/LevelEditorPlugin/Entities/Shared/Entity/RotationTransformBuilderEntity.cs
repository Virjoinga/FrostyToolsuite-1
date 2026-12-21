using LevelEditorPlugin.Library;
using System.Collections.Generic;
using System.Numerics;
using Frosty.Core.Extensions;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "RotationTransformBuilderEntityData")]
	public class RotationTransformBuilderEntity : LogicEntity
	{
		protected readonly int Property_Rotation = Frosty.Hash.Fnv1.HashString("Rotation");
		protected readonly int Property_Transform = Frosty.Hash.Fnv1.HashString("Transform");

		public new dynamic Data => data;
		public override string DisplayName => "RotationTransformBuilder";
		public override dynamic Realm => Data.Realm;
        public override IEnumerable<ConnectionDesc> Properties
        {
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("Rotation", Direction.In),
				new ConnectionDesc("Transform", Direction.Out)
			};
        }

		protected Property<dynamic> rotationProperty;
		protected Property<dynamic> transformProperty;

        public RotationTransformBuilderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			SetFlags(EntityFlags.HasLogic);
			rotationProperty = new Property<dynamic>(this, Property_Rotation).WithEbxType("Vec3");
			transformProperty = new Property<dynamic>(this, Property_Transform).WithEbxType("LinearTransform");
		}

        public override void OnPropertyChanged(int propertyHash)
        {
			if (propertyHash == rotationProperty.NameHash)
            {
				dynamic value = rotationProperty.Value;
				Matrix4x4 m = Matrix4x4.CreateRotationX(value.x) * Matrix4x4.CreateRotationY(value.y) * Matrix4x4.CreateRotationZ(value.z);
				transformProperty.Value = MakeLinearTransform(m);
				return;
            }
            base.OnPropertyChanged(propertyHash);
        }
    }
}

