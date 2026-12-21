using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "SettingEntityData")]
	public class SettingEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Setting";
		public override dynamic Realm => Data.Realm;

		public SettingEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

