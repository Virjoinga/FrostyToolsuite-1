using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CompareIntRangeEntityData")]
	public class CompareIntRangeEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CompareIntRange";
		public override dynamic Realm => Data.Realm;

		public CompareIntRangeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

