using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicsDrivenAnimationEntityData")]
	public class PhysicsDrivenAnimationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicsDrivenAnimation";
		public override dynamic Realm => Data.Realm;

		public PhysicsDrivenAnimationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

