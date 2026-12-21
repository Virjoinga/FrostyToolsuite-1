using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AwarenessTargetEntityData")]
	public class AwarenessTargetEntity : SpatialEntity
	{
		public new dynamic Data => data;
		public override dynamic Realm => Data.Realm;

		public AwarenessTargetEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

