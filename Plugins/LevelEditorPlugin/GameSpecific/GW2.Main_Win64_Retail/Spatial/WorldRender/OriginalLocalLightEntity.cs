using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "OriginalLocalLightEntityData")]
	public class OriginalLocalLightEntity : LocalLightEntity
	{
		public new dynamic Data => data;

		public OriginalLocalLightEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

