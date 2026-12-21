using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "FloatCurveEntityData")]
	public class FloatCurveEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "FloatCurve";
		public override dynamic Realm => Data.Realm;

		public FloatCurveEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

