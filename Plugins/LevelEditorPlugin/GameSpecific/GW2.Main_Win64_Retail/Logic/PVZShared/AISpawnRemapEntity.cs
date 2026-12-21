using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AISpawnRemapEntityData")]
	public class AISpawnRemapEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AISpawnRemap";

		public AISpawnRemapEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

