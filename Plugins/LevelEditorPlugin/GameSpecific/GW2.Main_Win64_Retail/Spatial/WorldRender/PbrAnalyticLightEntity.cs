using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PbrAnalyticLightEntityData")]
	public class PbrAnalyticLightEntity : LocalLightEntity
	{
		public new dynamic Data => data;

		public PbrAnalyticLightEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

