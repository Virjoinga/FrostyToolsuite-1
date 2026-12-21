using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AIDirectiveTeleportData")]
	public class AIDirectiveTeleport : AIDirective
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIDirectiveTeleport";

		public AIDirectiveTeleport(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

