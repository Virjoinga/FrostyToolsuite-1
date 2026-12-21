using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AIWaveDifficultyEntityData")]
	public class AIWaveDifficultyEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIWaveDifficulty";

		public AIWaveDifficultyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

