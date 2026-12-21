using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUIDisplaySettingsEntityData")]
	public class PVZUIDisplaySettingsEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUIDisplaySettings";

		public PVZUIDisplaySettingsEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

