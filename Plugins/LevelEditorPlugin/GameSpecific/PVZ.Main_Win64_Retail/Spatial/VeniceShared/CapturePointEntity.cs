using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CapturePointEntityData")]
	public class CapturePointEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public CapturePointEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

