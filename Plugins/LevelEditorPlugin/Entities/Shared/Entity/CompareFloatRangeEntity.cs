using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "CompareFloatRangeEntityData")]
#if true
	public class CompareFloatRangeEntity : LogicEntity
#else
	public class CompareFloatRangeEntity : CompareEntityBase
#endif
	{
		public new dynamic Data => data;
		public override string DisplayName => "CompareFloatRange";
		public override dynamic Realm => Data.Realm;

		public CompareFloatRangeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

