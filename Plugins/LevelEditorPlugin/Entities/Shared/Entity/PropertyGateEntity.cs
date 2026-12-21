using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "PropertyGateEntityData")]
	public class PropertyGateEntity : LogicEntity
	{
		protected readonly int Event_Open = Frosty.Hash.Fnv1.HashString("Open");
		protected readonly int Event_Close = Frosty.Hash.Fnv1.HashString("Close");
		protected readonly int Property_BoolIn = Frosty.Hash.Fnv1.HashString("BoolIn");
		protected readonly int Property_IntIn = Frosty.Hash.Fnv1.HashString("IntIn");
		protected readonly int Property_FloatIn = Frosty.Hash.Fnv1.HashString("FloatIn");
		protected readonly int Property_Vec3In = Frosty.Hash.Fnv1.HashString("Vec3In");
		protected readonly int Property_Vec4In = Frosty.Hash.Fnv1.HashString("Vec4In");
		protected readonly int Property_TransformIn = Frosty.Hash.Fnv1.HashString("TransformIn");
		protected readonly int Property_BoolOut = Frosty.Hash.Fnv1.HashString("BoolOut");
		protected readonly int Property_IntOut = Frosty.Hash.Fnv1.HashString("IntOut");
		protected readonly int Property_FloatOut = Frosty.Hash.Fnv1.HashString("FloatOut");
		protected readonly int Property_Vec3Out = Frosty.Hash.Fnv1.HashString("Vec3Out");
		protected readonly int Property_Vec4Out = Frosty.Hash.Fnv1.HashString("Vec4Out");
		protected readonly int Property_TransformOut = Frosty.Hash.Fnv1.HashString("TransformOut");

		public new dynamic Data => data;
		public override string DisplayName => "PropertyGate";
		public override dynamic Realm => Data.Realm;
        public override IEnumerable<ConnectionDesc> Events
        {
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("Open", Direction.In),
				new ConnectionDesc("Close", Direction.In)
			};
		}
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("BoolIn", Direction.In),
				new ConnectionDesc("IntIn", Direction.In),
				new ConnectionDesc("FloatIn", Direction.In),
				new ConnectionDesc("Vec3In", Direction.In),
				new ConnectionDesc("Vec4In", Direction.In),
				new ConnectionDesc("TransformIn", Direction.In),
				new ConnectionDesc("BoolOut", Direction.Out),
				new ConnectionDesc("IntOut", Direction.Out),
				new ConnectionDesc("FloatOut", Direction.Out),
				new ConnectionDesc("Vec3Out", Direction.Out),
				new ConnectionDesc("Vec4Out", Direction.Out),
				new ConnectionDesc("TransformOut", Direction.Out)
			};
		}

		protected Event<InputEvent> openEvent;
		protected Event<InputEvent> closeEvent;

		protected Property<bool> boolInProperty;
		protected Property<bool> boolOutProperty;
		protected Property<int> intInProperty;
		protected Property<int> intOutProperty;
		protected Property<float> floatInProperty;
		protected Property<float> floatOutProperty;
		protected Property<dynamic> vec3InProperty;
		protected Property<dynamic> vec3OutProperty;
		protected Property<dynamic> vec4InProperty;
		protected Property<dynamic> vec4OutProperty;
		protected Property<dynamic> transformInProperty;
		protected Property<dynamic> transformOutProperty;

		protected bool gateOpen;

		public PropertyGateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			SetFlags(EntityFlags.HasLogic);
			openEvent = new Event<InputEvent>(this, Event_Open);
			closeEvent = new Event<InputEvent>(this, Event_Close);

			boolInProperty = new Property<bool>(this, Property_BoolIn, Data.BoolIn);
			boolOutProperty = new Property<bool>(this, Property_BoolOut);
			intInProperty = new Property<int>(this, Property_IntIn, Data.IntIn);
			intOutProperty = new Property<int>(this, Property_IntOut);
			floatInProperty = new Property<float>(this, Property_FloatIn, Data.FloatIn);
			floatOutProperty = new Property<float>(this, Property_FloatOut);
			vec3InProperty = new Property<dynamic>(this, Property_Vec3In, Data.Vec3In).WithEbxType("Vec3");
			vec3OutProperty = new Property<dynamic>(this, Property_Vec3Out).WithEbxType("Vec3");
			vec4InProperty = new Property<dynamic>(this, Property_Vec4In, Data.Vec4In).WithEbxType("Vec4");
			vec4OutProperty = new Property<dynamic>(this, Property_Vec4Out).WithEbxType("Vec4");
			transformInProperty = new Property<dynamic>(this, Property_TransformIn, Data.TransformIn).WithEbxType("LinearTransform");
			transformOutProperty = new Property<dynamic>(this, Property_TransformOut).WithEbxType("LinearTransform");

			gateOpen = Data.Default;
		}

        public override void OnPropertyChanged(int propertyHash)
        {
			if (propertyHash == boolInProperty.NameHash)
			{
				if (gateOpen)
                {
					boolOutProperty.Value = boolInProperty.Value;
					return;
                }
			}

			// @todo: other types

            base.OnPropertyChanged(propertyHash);
        }

        public override void OnEvent(int eventHash)
        {
			if (eventHash == openEvent.NameHash)
			{
				gateOpen = true;
				if (Data.WritePropertyOnOpenGate)
				{
					// @todo
				}
				return;
			}
			else if (eventHash == closeEvent.NameHash)
			{
				gateOpen = false;
				return;
			}

            base.OnEvent(eventHash);
        }
    }
}

