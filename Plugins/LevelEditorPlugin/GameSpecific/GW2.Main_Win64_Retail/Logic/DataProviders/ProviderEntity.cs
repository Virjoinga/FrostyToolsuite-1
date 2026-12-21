using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ProviderEntityData")]
	public class ProviderEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Provider";
		public override dynamic Realm => Data.Realm;

		public ProviderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

