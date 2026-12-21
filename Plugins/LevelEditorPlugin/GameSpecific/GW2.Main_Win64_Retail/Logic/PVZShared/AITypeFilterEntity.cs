using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AITypeFilterEntityData")]
	public class AITypeFilterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AITypeFilter";
		public override dynamic Realm => Data.Realm;

		public AITypeFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

