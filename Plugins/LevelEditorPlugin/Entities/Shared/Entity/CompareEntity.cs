using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "CompareEntityData")]
	public class CompareEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Compare";
		public override dynamic Realm => Data.Realm;

		public CompareEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

