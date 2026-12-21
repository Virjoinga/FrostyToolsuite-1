using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ConditionalVec4EntityData")]
	public class ConditionalVec4Entity : ConditionalStateEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ConditionalVec4";
		public override dynamic Realm => Data.Realm;

		public ConditionalVec4Entity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

