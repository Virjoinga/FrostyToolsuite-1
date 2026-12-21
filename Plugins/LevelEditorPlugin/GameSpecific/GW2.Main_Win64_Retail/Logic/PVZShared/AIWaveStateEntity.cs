using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AIWaveStateEntityData")]
	public class AIWaveStateEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIWaveState";

		public AIWaveStateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

