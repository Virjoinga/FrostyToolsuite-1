using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BoolProviderEntityData")]
	public class BoolProviderEntity : ProviderEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BoolProvider";
		public override dynamic Realm => Data.Realm;

		public BoolProviderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

