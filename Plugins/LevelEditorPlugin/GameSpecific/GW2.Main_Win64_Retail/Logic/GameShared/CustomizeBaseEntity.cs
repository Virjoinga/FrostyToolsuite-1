using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CustomizeBaseEntityData")]
	public class CustomizeBaseEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CustomizeBase";
		public override dynamic Realm => Data.Realm;

		public CustomizeBaseEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

