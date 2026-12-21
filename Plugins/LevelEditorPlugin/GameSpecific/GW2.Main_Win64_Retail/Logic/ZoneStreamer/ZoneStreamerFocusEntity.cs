using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ZoneStreamerFocusEntityData")]
	public class ZoneStreamerFocusEntity : ZoneStreamerLogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ZoneStreamerFocus";
		public override dynamic Realm => Data.Realm;

		public ZoneStreamerFocusEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

