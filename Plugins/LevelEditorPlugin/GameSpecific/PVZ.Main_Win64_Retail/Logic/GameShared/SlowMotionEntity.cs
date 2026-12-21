using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SlowMotionEntityData")]
	public class SlowMotionEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SlowMotion";
		public override dynamic Realm => Data.Realm;

		public SlowMotionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

