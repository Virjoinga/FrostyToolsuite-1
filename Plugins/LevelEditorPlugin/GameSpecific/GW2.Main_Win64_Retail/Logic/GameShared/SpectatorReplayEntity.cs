using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SpectatorReplayEntityData")]
	public class SpectatorReplayEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SpectatorReplay";

		public SpectatorReplayEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

