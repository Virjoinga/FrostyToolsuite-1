using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoldierAreaTeleportEntityData")]
	public class SoldierAreaTeleportEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoldierAreaTeleport";

		public SoldierAreaTeleportEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

