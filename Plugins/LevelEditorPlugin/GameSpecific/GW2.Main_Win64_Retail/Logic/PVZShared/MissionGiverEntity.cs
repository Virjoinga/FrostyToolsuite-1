using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "MissionGiverEntityData")]
	public class MissionGiverEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "MissionGiver";

		public MissionGiverEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

