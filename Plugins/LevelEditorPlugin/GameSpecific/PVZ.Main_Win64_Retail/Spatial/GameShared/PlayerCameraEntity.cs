using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PlayerCameraEntityData")]
	public class PlayerCameraEntity : CameraEntityBase
	{
		public new dynamic Data => data;

		public PlayerCameraEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

