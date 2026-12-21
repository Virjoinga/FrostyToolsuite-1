using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DayNightInterrogatorEntityData")]
	public class DayNightInterrogatorEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DayNightInterrogator";
		public override dynamic Realm => Data.Realm;

		public DayNightInterrogatorEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

