using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZWeaponAntEventEntityData")]
	public class PVZWeaponAntEventEntity : AntEventEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZWeaponAntEvent";

		public PVZWeaponAntEventEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

