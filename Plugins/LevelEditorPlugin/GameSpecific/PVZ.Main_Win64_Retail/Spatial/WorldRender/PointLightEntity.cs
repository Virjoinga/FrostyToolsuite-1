using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PointLightEntityData")]
	public class PointLightEntity : LocalLightEntity
	{
		public new dynamic Data => data;

		public PointLightEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

