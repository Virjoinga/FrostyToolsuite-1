using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZBlazeSettingEntityData")]
	public class PVZBlazeSettingEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZBlazeSetting";

		public PVZBlazeSettingEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

