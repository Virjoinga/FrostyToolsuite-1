using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TeamFilterEntityData")]
	public class TeamFilterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TeamFilter";
		public override dynamic Realm => Data.Realm;

		public TeamFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

