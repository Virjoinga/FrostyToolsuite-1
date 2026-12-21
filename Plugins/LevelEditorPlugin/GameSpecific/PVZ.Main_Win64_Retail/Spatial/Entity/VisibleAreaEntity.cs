using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VisibleAreaEntityData")]
	public class VisibleAreaEntity : SpatialEntity
	{
		public new dynamic Data => data;
		public override dynamic Realm => Data.Realm;

		public VisibleAreaEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

