using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AIWaveManagerEntityData")]
	public class AIWaveManagerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIWaveManager";
		public override dynamic Realm => Data.Realm;

		public AIWaveManagerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

