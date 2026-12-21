using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ClientPlayerInputPlaybackEntityData")]
	public class ClientPlayerInputPlaybackEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClientPlayerInputPlayback";
		public override dynamic Realm => Data.Realm;

		public ClientPlayerInputPlaybackEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

