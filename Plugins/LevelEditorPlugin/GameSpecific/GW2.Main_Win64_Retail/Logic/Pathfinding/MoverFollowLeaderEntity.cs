using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "MoverFollowLeaderEntityData")]
	public class MoverFollowLeaderEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "MoverFollowLeader";

		public MoverFollowLeaderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

