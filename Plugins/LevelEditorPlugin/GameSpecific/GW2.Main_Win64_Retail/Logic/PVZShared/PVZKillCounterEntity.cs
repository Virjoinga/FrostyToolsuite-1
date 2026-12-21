using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZKillCounterEntityData")]
	public class PVZKillCounterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZKillCounter";

		public PVZKillCounterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

