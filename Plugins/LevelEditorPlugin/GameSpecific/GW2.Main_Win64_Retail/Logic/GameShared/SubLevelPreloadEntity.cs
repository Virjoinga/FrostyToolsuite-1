using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SubLevelPreloadEntityData")]
	public class SubLevelPreloadEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SubLevelPreload";
		public override dynamic Realm => Data.Realm;

		public SubLevelPreloadEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

