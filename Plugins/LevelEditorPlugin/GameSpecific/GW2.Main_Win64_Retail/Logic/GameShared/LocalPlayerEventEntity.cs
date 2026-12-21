using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LocalPlayerEventEntityData")]
	public class LocalPlayerEventEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "LocalPlayerEvent";
		public override dynamic Realm => Data.Realm;

		public LocalPlayerEventEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

