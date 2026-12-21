using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ZoneStreamerLogicEntityData")]
	public class ZoneStreamerLogicEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ZoneStreamerLogic";
		public override dynamic Realm => Data.Realm;

		public ZoneStreamerLogicEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

