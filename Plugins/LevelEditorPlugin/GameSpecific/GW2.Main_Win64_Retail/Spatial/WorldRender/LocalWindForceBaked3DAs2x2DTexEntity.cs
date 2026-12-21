using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LocalWindForceBaked3DAs2x2DTexEntityData")]
	public class LocalWindForceBaked3DAs2x2DTexEntity : LocalWindForceEntityBase
	{
		public new dynamic Data => data;

		public LocalWindForceBaked3DAs2x2DTexEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

