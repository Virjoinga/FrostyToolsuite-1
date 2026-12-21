using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "StringCompareEntityData")]
	public class StringCompareEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "StringCompare";
		public override dynamic Realm => Data.Realm;

		public StringCompareEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

