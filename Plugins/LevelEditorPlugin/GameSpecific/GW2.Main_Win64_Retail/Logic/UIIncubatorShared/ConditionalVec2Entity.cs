using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ConditionalVec2EntityData")]
	public class ConditionalVec2Entity : ConditionalStateEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ConditionalVec2";
		public override dynamic Realm => Data.Realm;

		public ConditionalVec2Entity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

