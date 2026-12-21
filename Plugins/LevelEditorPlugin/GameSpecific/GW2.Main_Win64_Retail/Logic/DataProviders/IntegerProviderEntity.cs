using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "IntegerProviderEntityData")]
	public class IntegerProviderEntity : ProviderEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "IntegerProvider";
		public override dynamic Realm => Data.Realm;

		public IntegerProviderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

