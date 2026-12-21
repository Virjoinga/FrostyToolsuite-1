using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AIGameActionEntityData")]
	public class AIGameActionEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIGameAction";

		public AIGameActionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

