using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZAnimatedTargetZoneEntityData")]
	public class PVZAnimatedTargetZoneEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZAnimatedTargetZone";
		public override dynamic Realm => Data.Realm;

		public PVZAnimatedTargetZoneEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

