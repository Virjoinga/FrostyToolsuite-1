using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AIControlEntityData")]
	public class AIControlEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIControl";

		public AIControlEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

