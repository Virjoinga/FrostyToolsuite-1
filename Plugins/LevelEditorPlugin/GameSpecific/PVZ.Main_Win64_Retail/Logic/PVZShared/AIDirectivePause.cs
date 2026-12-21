using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AIDirectivePauseData")]
	public class AIDirectivePause : AIDirective
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIDirectivePause";

		public AIDirectivePause(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

