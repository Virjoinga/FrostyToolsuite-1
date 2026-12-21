using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUIMiscSettingsEntityData")]
	public class PVZUIMiscSettingsEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUIMiscSettings";

		public PVZUIMiscSettingsEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

