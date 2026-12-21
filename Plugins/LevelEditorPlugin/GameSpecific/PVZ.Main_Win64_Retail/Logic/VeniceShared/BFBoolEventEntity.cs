using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BFBoolEventEntityData")]
	public class BFBoolEventEntity : BoolEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BFBoolEvent";
		public override dynamic Realm => Data.Realm;

		public BFBoolEventEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

