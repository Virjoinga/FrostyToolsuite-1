using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TransformProviderEntityData")]
	public class TransformProviderEntity : ProviderEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TransformProvider";
		public override dynamic Realm => Data.Realm;

		public TransformProviderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

