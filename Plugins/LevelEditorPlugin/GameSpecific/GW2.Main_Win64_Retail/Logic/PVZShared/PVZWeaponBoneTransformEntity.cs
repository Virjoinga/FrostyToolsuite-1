using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZWeaponBoneTransformEntityData")]
	public class PVZWeaponBoneTransformEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZWeaponBoneTransform";

		public PVZWeaponBoneTransformEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

