using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ProceduralAwarenessTargetEntityData")]
	public class ProceduralAwarenessTargetEntity : SpatialEntity
	{
		public new dynamic Data => data;
		public override dynamic Realm => Data.Realm;

		public ProceduralAwarenessTargetEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

