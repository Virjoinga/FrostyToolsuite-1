using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TargetCameraEntityData")]
	public class TargetCameraEntity : CameraEntityBase
	{
		public new dynamic Data => data;

		public TargetCameraEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

