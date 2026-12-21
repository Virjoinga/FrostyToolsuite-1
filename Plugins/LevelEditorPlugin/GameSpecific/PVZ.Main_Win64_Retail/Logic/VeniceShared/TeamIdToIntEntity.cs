using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TeamIdToIntEntityData")]
	public class TeamIdToIntEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TeamIdToInt";
		public override dynamic Realm => Data.Realm;

		public TeamIdToIntEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

