using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "GameReportIntervalEntityData")]
	public class GameReportIntervalEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "GameReportInterval";

		public GameReportIntervalEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

