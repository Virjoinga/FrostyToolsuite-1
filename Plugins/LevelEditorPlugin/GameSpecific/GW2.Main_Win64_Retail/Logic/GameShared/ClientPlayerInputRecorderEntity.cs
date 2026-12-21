using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ClientPlayerInputRecorderEntityData")]
	public class ClientPlayerInputRecorderEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClientPlayerInputRecorder";
		public override dynamic Realm => Data.Realm;

		public ClientPlayerInputRecorderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

