using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "MatchSyncEntityData")]
	public class MatchSyncEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "MatchSync";
		public override dynamic Realm => Data.Realm;

		public MatchSyncEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

