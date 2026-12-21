using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TeleportEntityData")]
	public class TeleportEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Teleport";

		public TeleportEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

