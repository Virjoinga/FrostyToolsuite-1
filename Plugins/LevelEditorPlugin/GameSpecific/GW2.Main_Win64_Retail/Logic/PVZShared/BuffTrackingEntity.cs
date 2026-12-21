using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BuffTrackingEntityData")]
	public class BuffTrackingEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BuffTracking";
		public override dynamic Realm => Data.Realm;

		public BuffTrackingEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

