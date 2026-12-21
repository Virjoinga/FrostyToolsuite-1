using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PvzObjectiveEntityData")]
	public class PvzObjectiveEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PvzObjective";

		public PvzObjectiveEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

