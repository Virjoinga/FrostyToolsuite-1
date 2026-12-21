using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AIAwarenessTargetEntityData")]
	public class AIAwarenessTargetEntity : SpatialEntity
	{
		public new dynamic Data => data;
		public override dynamic Realm => Data.Realm;

		public AIAwarenessTargetEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

