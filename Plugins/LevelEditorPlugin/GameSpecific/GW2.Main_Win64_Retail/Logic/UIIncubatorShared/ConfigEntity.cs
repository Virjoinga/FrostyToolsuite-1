using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ConfigEntityData")]
	public class ConfigEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Config";
		public override dynamic Realm => Data.Realm;

		public ConfigEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

