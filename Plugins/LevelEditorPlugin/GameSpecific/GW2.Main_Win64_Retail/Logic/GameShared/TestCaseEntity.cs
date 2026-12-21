using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TestCaseEntityData")]
	public class TestCaseEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TestCase";
		public override dynamic Realm => Data.Realm;

		public TestCaseEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

