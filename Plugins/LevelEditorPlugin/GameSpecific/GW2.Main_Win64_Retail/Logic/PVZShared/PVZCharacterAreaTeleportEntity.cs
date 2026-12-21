using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterAreaTeleportEntityData")]
	public class PVZCharacterAreaTeleportEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCharacterAreaTeleport";

		public PVZCharacterAreaTeleportEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

