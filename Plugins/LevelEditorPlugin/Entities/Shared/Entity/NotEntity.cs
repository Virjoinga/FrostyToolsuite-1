using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "NotEntityData")]
	public class NotEntity : LogicEntity
	{
		protected readonly int Property_In = Frosty.Hash.Fnv1.HashString("In");
		protected readonly int Property_Out = Frosty.Hash.Fnv1.HashString("Out");

		public new dynamic Data => data;
		public override string DisplayName => "Not";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("In", Direction.In, typeof(bool)),
				new ConnectionDesc("Out", Direction.Out, typeof(bool)),
			};
		}

		protected Property<bool> inProperty;
		protected Property<bool> outProperty;

		public NotEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			SetFlags(EntityFlags.HasLogic);
			inProperty = new Property<bool>(this, Property_In, Data.In);
			outProperty = new Property<bool>(this, Property_Out);
		}

        public override void OnPropertyChanged(int propertyHash)
        {
			if (propertyHash == inProperty.NameHash)
			{
				outProperty.Value = !inProperty.Value;
				return;
			}

            base.OnPropertyChanged(propertyHash);
        }
    }
}

