using LevelEditorPlugin.Library;
using System.Collections.Generic;
using System.Numerics;
using Frosty.Core.Extensions;
using Frosty.Core.Viewport;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "TransformMultiplierEntityData")]
	public class TransformMultiplierEntity : LogicEntity
	{
		protected readonly int Property_In1 = Frosty.Hash.Fnv1.HashString("In1");
		protected readonly int Property_In2 = Frosty.Hash.Fnv1.HashString("In2");
		protected readonly int Property_Out = Frosty.Hash.Fnv1.HashString("Out");

		public new dynamic Data => data;
		public override string DisplayName => "TransformMultiplier";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("In1", Direction.In),
				new ConnectionDesc("In2", Direction.In),
				new ConnectionDesc("Out", Direction.Out)
			};
		}

		protected Property<dynamic> inProperty1;
		protected Property<dynamic> inProperty2;
		protected Property<dynamic> outProperty;

		public TransformMultiplierEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			SetFlags(EntityFlags.HasLogic);
			inProperty1 = new Property<dynamic>(this, Property_In1, Data.In1).WithEbxType("LinearTransform");
			inProperty2 = new Property<dynamic>(this, Property_In2, Data.In2).WithEbxType("LinearTransform");
			outProperty = new Property<dynamic>(this, Property_Out, EbxHelper.Create("LinearTransform")).WithEbxType("LinearTransform");
		}

        public override void OnPropertyChanged(int propertyHash)
        {
			if (propertyHash == inProperty1.NameHash || propertyHash == inProperty2.NameHash)
			{
				Matrix4x4 m1 = SharpDXUtils.FromLinearTransform(inProperty1.Value);
				Matrix4x4 m2 = SharpDXUtils.FromLinearTransform(inProperty2.Value);
				outProperty.Value = MakeLinearTransform(m1 * m2);
				return;
			}

            base.OnPropertyChanged(propertyHash);
        }
    }
}

