using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "FriendZoneDebugRenderEntityData")]
	public class FriendZoneDebugRenderEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "FriendZoneDebugRender";
		public override dynamic Realm => Data.Realm;

		public FriendZoneDebugRenderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

