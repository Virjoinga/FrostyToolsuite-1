using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "LocalWindForceConeEntityData")]
	public class LocalWindForceConeEntity : LocalWindForceEntityBase
	{
		public new dynamic Data => data;

		public LocalWindForceConeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

