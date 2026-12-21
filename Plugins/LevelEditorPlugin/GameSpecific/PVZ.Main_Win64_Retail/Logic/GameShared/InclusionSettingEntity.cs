using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "InclusionSettingEntityData")]
	public class InclusionSettingEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "InclusionSetting";
		public override dynamic Realm => Data.Realm;

		public InclusionSettingEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

