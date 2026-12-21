using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ScoreInfoEntityData")]
	public class ScoreInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ScoreInfo";

		public ScoreInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

