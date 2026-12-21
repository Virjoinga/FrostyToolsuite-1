using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TacticalObjectiveEntityData")]
	public class TacticalObjectiveEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TacticalObjective";

		public TacticalObjectiveEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

