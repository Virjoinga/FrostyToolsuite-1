using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TeamCastEntityData")]
	public class TeamCastEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TeamCast";
		public override dynamic Realm => Data.Realm;

		public TeamCastEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

