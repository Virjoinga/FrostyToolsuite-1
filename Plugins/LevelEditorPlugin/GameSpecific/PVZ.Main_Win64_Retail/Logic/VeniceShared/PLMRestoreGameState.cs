using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PLMRestoreGameStateData")]
	public class PLMRestoreGameState : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PLMRestoreGameState";
		public override dynamic Realm => Data.Realm;

		public PLMRestoreGameState(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

