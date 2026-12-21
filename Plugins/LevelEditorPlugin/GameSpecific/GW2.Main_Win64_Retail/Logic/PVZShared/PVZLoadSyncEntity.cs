using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZLoadSyncEntityData")]
	public class PVZLoadSyncEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZLoadSync";
		public override dynamic Realm => Data.Realm;

		public PVZLoadSyncEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

