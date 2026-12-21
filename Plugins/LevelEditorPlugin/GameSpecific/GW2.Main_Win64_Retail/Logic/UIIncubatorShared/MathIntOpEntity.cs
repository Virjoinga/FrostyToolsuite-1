using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "MathIntOpEntityData")]
	public class MathIntOpEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "MathIntOp";
		public override dynamic Realm => Data.Realm;

		public MathIntOpEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

