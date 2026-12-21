using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PlayerProxyEntityData")]
	public class PlayerProxyEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlayerProxy";

		public PlayerProxyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

