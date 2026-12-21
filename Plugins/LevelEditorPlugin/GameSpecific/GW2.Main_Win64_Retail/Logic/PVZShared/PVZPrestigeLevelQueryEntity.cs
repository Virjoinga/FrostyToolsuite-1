using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZPrestigeLevelQueryEntityData")]
	public class PVZPrestigeLevelQueryEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZPrestigeLevelQuery";
		public override dynamic Realm => Data.Realm;

		public PVZPrestigeLevelQueryEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

