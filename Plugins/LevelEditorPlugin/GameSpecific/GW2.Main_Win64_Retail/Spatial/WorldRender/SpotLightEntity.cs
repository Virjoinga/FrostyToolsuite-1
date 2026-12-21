using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SpotLightEntityData")]
	public class SpotLightEntity : OriginalLocalLightEntity
	{
		public new dynamic Data => data;

		public SpotLightEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

