using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CustomizeSoldierEntityData")]
	public class CustomizeSoldierEntity : CustomizeBaseEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CustomizeSoldier";
		public override dynamic Realm => Data.Realm;

		public CustomizeSoldierEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

