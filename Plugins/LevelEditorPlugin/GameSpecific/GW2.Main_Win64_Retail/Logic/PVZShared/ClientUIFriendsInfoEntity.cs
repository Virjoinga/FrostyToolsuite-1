using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ClientUIFriendsInfoEntityData")]
	public class ClientUIFriendsInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClientUIFriendsInfo";

		public ClientUIFriendsInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

