using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "BoolToEventEntityData")]
	public class BoolToEventEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BoolToEvent";
		public override dynamic Realm => Data.Realm;

		public BoolToEventEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

