using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "StopWatchEntityData")]
	public class StopWatchEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "StopWatch";
		public override dynamic Realm => Data.Realm;

		public StopWatchEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

