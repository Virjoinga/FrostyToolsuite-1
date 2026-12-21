using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ConditionalIntEntityData")]
	public class ConditionalIntEntity : ConditionalStateEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ConditionalInt";
		public override dynamic Realm => Data.Realm;

		public ConditionalIntEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

