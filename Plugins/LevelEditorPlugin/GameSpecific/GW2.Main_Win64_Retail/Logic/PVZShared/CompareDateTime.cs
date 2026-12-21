using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CompareDateTimeData")]
	public class CompareDateTime : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CompareDateTime";
		public override dynamic Realm => Data.Realm;

		public CompareDateTime(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

