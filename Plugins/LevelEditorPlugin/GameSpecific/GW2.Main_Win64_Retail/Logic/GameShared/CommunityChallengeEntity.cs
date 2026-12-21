using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CommunityChallengeEntityData")]
	public class CommunityChallengeEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CommunityChallenge";
		public override dynamic Realm => Data.Realm;

		public CommunityChallengeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

