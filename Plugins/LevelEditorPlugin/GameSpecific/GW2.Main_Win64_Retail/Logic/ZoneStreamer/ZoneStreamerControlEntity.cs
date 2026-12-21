using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ZoneStreamerControlEntityData")]
	public class ZoneStreamerControlEntity : ZoneStreamerLogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ZoneStreamerControl";
		public override dynamic Realm => Data.Realm;

		public ZoneStreamerControlEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

