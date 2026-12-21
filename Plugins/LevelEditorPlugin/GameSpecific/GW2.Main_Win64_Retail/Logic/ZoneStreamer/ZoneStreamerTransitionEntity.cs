using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ZoneStreamerTransitionEntityData")]
	public class ZoneStreamerTransitionEntity : ZoneStreamerLogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ZoneStreamerTransition";
		public override dynamic Realm => Data.Realm;

		public ZoneStreamerTransitionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

