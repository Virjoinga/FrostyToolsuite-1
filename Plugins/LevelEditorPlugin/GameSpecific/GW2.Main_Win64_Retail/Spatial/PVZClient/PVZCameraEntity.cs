using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCameraEntityData")]
	public class PVZCameraEntity : CameraEntity
	{
		public new dynamic Data => data;

		public PVZCameraEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

