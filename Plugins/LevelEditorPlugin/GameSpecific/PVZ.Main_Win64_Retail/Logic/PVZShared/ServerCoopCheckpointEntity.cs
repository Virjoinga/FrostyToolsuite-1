using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ServerCoopCheckpointEntityData")]
	public class ServerCoopCheckpointEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ServerCoopCheckpoint";

		public ServerCoopCheckpointEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

