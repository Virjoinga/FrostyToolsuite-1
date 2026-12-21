using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DayNightSetupEntityData")]
	public class DayNightSetupEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DayNightSetup";
		public override dynamic Realm => Data.Realm;

		public DayNightSetupEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

