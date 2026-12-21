using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ConditionalVec3EntityData")]
	public class ConditionalVec3Entity : ConditionalStateEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ConditionalVec3";
		public override dynamic Realm => Data.Realm;

		public ConditionalVec3Entity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

