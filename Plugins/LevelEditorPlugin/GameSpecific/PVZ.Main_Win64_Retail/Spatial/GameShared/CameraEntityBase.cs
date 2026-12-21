using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CameraEntityBaseData")]
	public class CameraEntityBase : SpatialEntity
	{
		public new dynamic Data => data;

		public CameraEntityBase(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

