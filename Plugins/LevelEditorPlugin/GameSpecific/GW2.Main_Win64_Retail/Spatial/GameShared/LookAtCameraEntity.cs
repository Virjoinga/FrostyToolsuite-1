using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LookAtCameraEntityData")]
	public class LookAtCameraEntity : CameraEntity
	{
		public new dynamic Data => data;

		public LookAtCameraEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

