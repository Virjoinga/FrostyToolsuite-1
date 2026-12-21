using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TeamEventEntityData")]
	public class TeamEventEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TeamEvent";
		public override dynamic Realm => Data.Realm;

		public TeamEventEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

