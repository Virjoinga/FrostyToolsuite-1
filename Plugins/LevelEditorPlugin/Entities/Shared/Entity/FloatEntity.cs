using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "FloatEntityData")]
	public class FloatEntity : LogicEntity
	{
		protected readonly int Property_Value = Frosty.Hash.Fnv1.HashString("Value");

		public new dynamic Data => data;
		public override string DisplayName => "Float";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("Value", Direction.Out, typeof(float))
			};
		}
        public override IEnumerable<string> HeaderRows
        {
			get => new List<string>()
			{
				$"DefaultValue: {Data.DefaultValue}"
			};
        }

		protected Property<float> valueProperty;

        public FloatEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			SetFlags(EntityFlags.HasLogic);
			valueProperty = new Property<float>(this, Property_Value);
		}

        public override void BeginSimulation()
        {
            base.BeginSimulation();

			if (valueProperty.IsUnset)
			{
				valueProperty.Value = Data.DefaultValue;
			}
        }
    }
}

