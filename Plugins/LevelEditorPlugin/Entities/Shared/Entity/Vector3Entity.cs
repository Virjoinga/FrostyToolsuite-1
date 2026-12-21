using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "Vector3EntityData")]
	public class Vector3Entity : LogicEntity
	{
		protected readonly int Property_Vector = Frosty.Hash.Fnv1.HashString("Vector");
		public new dynamic Data => data;
		public override string DisplayName => "Vector3";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("Vector", Direction.Out)
			};
		}
		public override IEnumerable<string> HeaderRows
        {
			get => new List<string>()
			{
				$"DefaultVec3: ({Data.DefaultVec3.x}/{Data.DefaultVec3.y}/{Data.DefaultVec3.z})"
			};
        }

		protected Property<dynamic> vectorProperty;

        public Vector3Entity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			SetFlags(EntityFlags.HasLogic);
			vectorProperty = new Property<dynamic>(this, Property_Vector).WithEbxType("Vec3");
		}

        public override void BeginSimulation()
        {
            base.BeginSimulation();

			if (vectorProperty.IsUnset)
			{
				vectorProperty.Value = Data.DefaultVec3;
			}
        }
    }
}

