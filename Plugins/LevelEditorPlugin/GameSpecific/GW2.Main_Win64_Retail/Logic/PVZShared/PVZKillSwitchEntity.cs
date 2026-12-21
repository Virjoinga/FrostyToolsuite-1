using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZKillSwitchEntityData")]
	public class PVZKillSwitchEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZKillSwitch";
		public override dynamic Realm => Data.Realm;

		public PVZKillSwitchEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

