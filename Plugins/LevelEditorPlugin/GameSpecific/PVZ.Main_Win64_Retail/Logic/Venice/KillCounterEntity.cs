using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "KillCounterEntityData")]
	public class KillCounterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "KillCounter";

		public KillCounterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

