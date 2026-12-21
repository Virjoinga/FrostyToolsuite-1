using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TeamLifeCounterEntityData")]
	public class TeamLifeCounterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TeamLifeCounter";

		public TeamLifeCounterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

