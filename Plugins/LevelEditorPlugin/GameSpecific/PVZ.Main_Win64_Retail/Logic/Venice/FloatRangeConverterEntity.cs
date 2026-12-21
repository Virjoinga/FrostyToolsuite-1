using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "FloatRangeConverterEntityData")]
	public class FloatRangeConverterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "FloatRangeConverter";
		public override dynamic Realm => Data.Realm;

		public FloatRangeConverterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

