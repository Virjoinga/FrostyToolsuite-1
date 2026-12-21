using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIMigrateDataEntityData")]
	public class UIMigrateDataEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIMigrateData";

		public UIMigrateDataEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

