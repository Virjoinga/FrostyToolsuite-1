using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SpectatorEntityData")]
	public class SpectatorEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Spectator";

		public SpectatorEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

