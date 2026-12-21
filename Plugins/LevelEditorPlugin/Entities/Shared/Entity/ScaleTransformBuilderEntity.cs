using LevelEditorPlugin.Library;
using System.Collections.Generic;
using System.Numerics;
using Frosty.Core.Extensions;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "ScaleTransformBuilderEntityData")]
	public class ScaleTransformBuilderEntity : LogicEntity
	{
		protected readonly int Property_Scale = Frosty.Hash.Fnv1.HashString("Scale");
		protected readonly int Property_Transform = Frosty.Hash.Fnv1.HashString("Transform");

		public new dynamic Data => data;
		public override string DisplayName => "ScaleTransformBuilder";
		public override dynamic Realm => Data.Realm;
        public override IEnumerable<ConnectionDesc> Properties
        {
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("Scale", Direction.In, EbxHelper.GetType("Vec3")),
				new ConnectionDesc("Transform", Direction.Out, EbxHelper.GetType("LinearTransform"))
			};
        }

		protected Property<dynamic> scaleProperty;
		protected Property<dynamic> transformProperty;

        public ScaleTransformBuilderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			SetFlags(EntityFlags.HasLogic);
			scaleProperty = new Property<dynamic>(this, Property_Scale, Data.Scale).WithEbxType("Vec3");
			transformProperty = new Property<dynamic>(this, Property_Transform, EbxHelper.Create("LinearTransform")).WithEbxType("LinearTransform");
		}

        public override void OnPropertyChanged(int propertyHash)
        {
			if (propertyHash == scaleProperty.NameHash)
			{
				Matrix4x4 m = Matrix4x4.CreateScale(scaleProperty.Value.x, scaleProperty.Value.y, scaleProperty.Value.z);
				transformProperty.Value = MakeLinearTransform(m);

				return;
			}

            base.OnPropertyChanged(propertyHash);
        }
    }
}

