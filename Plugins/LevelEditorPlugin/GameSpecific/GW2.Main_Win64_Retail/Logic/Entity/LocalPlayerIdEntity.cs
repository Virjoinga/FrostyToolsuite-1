using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LocalPlayerIdEntityData")]
	public class LocalPlayerIdEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "LocalPlayerId";
		public override dynamic Realm => Data.Realm;

		public LocalPlayerIdEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

