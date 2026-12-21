using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PointLightEntityData")]
	public class PointLightEntity : OriginalLocalLightEntity
	{
		public new dynamic Data => data;

		public PointLightEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

