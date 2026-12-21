using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TeamEntityData")]
	public class TeamEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Team";

		public TeamEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

