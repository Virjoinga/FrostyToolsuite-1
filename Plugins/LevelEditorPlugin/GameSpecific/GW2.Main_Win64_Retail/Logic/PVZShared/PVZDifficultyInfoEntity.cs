using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZDifficultyInfoEntityData")]
	public class PVZDifficultyInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZDifficultyInfo";

		public PVZDifficultyInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

