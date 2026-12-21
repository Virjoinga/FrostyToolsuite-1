using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SyncedIntEntityData")]
	public class SyncedIntEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SyncedInt";

		public SyncedIntEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

