using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CameraEntityData")]
	public class CameraEntity : CameraEntityBase
	{
		public new dynamic Data => data;

		public CameraEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

