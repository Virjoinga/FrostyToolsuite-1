using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AssertEntityData")]
	public class AssertEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Assert";
		public override dynamic Realm => Data.Realm;

		public AssertEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

