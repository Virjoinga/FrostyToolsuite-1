using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BinaryOpEntityData")]
	public class BinaryOpEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BinaryOp";
		public override dynamic Realm => Data.Realm;

		public BinaryOpEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

