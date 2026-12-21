using LevelEditorPlugin.Library;
using System;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "RandomFloatEntityData")]
	public class RandomFloatEntity : LogicEntity
	{
		protected readonly int Property_Out = Frosty.Hash.Fnv1.HashString("Out");

		public new dynamic Data => data;
		public override string DisplayName => "RandomFloat";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("Out", Direction.Out)
			};
		}

		protected Property<float> outProperty;
		protected static Random rand;

		public RandomFloatEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			SetFlags(EntityFlags.HasLogic);
			outProperty = new Property<float>(this, Property_Out);
			if (rand == null)
			{
				rand = new Random();
			}
		}

        public override void BeginSimulation()
        {
            base.BeginSimulation();
			outProperty.Value = (float)rand.NextDouble();
        }
    }
}

