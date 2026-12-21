using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SubLevelStatusEntityData")]
	public class SubLevelStatusEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SubLevelStatus";
		public override dynamic Realm => Data.Realm;

		public SubLevelStatusEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

