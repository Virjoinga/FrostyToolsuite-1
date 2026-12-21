using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "FloatProviderEntityData")]
	public class FloatProviderEntity : ProviderEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "FloatProvider";
		public override dynamic Realm => Data.Realm;

		public FloatProviderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

