using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ClientTransformBroadcastEntityData")]
	public class ClientTransformBroadcastEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClientTransformBroadcast";

		public ClientTransformBroadcastEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

