using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WeaponLagEntityData")]
	public class WeaponLagEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "WeaponLag";

		public WeaponLagEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

