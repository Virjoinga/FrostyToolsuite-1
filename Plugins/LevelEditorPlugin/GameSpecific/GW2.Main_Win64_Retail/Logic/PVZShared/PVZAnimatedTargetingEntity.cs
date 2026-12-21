using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZAnimatedTargetingEntityData")]
	public class PVZAnimatedTargetingEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZAnimatedTargeting";
		public override dynamic Realm => Data.Realm;

		public PVZAnimatedTargetingEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

