using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "GeometryTriggerEntityData")]
	public class GeometryTriggerEntity : AreaTriggerEntity
	{
		public new dynamic Data => data;
		public override dynamic Realm => Data.Realm;

		public GeometryTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

