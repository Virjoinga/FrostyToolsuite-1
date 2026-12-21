using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PlayerIdTrackerEntityData")]
	public class PlayerIdTrackerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlayerIdTracker";
		public override dynamic Realm => Data.Realm;

		public PlayerIdTrackerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

