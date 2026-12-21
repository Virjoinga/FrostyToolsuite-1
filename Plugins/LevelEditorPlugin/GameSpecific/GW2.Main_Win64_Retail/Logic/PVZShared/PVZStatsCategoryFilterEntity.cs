using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZStatsCategoryFilterEntityData")]
	public class PVZStatsCategoryFilterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZStatsCategoryFilter";
		public override dynamic Realm => Data.Realm;

		public PVZStatsCategoryFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

