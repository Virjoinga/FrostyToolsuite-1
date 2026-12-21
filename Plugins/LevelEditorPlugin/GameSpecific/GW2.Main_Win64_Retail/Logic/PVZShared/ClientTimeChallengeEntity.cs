using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ClientTimeChallengeEntityData")]
	public class ClientTimeChallengeEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClientTimeChallenge";

		public ClientTimeChallengeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

