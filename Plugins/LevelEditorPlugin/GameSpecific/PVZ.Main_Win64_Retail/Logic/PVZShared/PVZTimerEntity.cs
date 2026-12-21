using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZTimerEntityData")]
	public class PVZTimerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZTimer";

		public PVZTimerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

