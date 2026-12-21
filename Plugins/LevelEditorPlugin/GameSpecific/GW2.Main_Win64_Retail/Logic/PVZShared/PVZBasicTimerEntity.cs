using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZBasicTimerEntityData")]
	public class PVZBasicTimerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZBasicTimer";
		public override dynamic Realm => Data.Realm;

		public PVZBasicTimerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

