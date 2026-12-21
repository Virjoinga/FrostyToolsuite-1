using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUIControlSettingsEntityData")]
	public class PVZUIControlSettingsEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUIControlSettings";

		public PVZUIControlSettingsEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

