using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZFloatRangeConverterEntityData")]
	public class PVZFloatRangeConverterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZFloatRangeConverter";
		public override dynamic Realm => Data.Realm;

		public PVZFloatRangeConverterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

