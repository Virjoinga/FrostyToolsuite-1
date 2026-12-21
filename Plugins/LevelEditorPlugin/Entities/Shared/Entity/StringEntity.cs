using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "StringEntityData")]
	public class StringEntity : LogicEntity
	{
		protected readonly int Property_String = Frosty.Hash.Fnv1.HashString("String");

		public new dynamic Data => data;
		public override string DisplayName => "String";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("DefaultString", Direction.In),
				new ConnectionDesc("String", Direction.Out)
			};
		}

		protected Property<FrostySdk.Ebx.CString> stringProperty;

		public StringEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			SetFlags(EntityFlags.HasLogic);
			stringProperty = new Property<FrostySdk.Ebx.CString>(this, Property_String);
		}

        public override void BeginSimulation()
        {
            base.BeginSimulation();

			if (stringProperty.IsUnset)
			{
				stringProperty.Value = Data.DefaultString;
			}
		}
    }
}

