using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZSoldierEntityData")]
	public class PVZSoldierEntity : SoldierEntity
	{
		public new dynamic Data => data;

		public PVZSoldierEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

