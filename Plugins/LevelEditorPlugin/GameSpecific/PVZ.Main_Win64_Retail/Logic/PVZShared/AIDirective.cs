using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AIDirectiveData")]
	public class AIDirective : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIDirective";

		public AIDirective(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

