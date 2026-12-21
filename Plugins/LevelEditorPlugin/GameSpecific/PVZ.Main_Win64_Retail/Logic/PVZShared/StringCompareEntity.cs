using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "StringCompareEntityData")]
	public class StringCompareEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "StringCompare";

		public StringCompareEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

