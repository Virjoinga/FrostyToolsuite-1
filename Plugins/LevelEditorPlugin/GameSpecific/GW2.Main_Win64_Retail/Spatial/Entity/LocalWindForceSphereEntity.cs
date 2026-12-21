using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LocalWindForceSphereEntityData")]
	public class LocalWindForceSphereEntity : LocalWindForceEntityBase
	{
		public new dynamic Data => data;

		public LocalWindForceSphereEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

