using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZPermissionsInfoEntityData")]
	public class PVZPermissionsInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZPermissionsInfo";

		public PVZPermissionsInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

