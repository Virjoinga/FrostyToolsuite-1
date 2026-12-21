using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PbrTubeLightEntityData")]
	public class PbrTubeLightEntity : PbrAnalyticLightEntity
	{
		public new dynamic Data => data;

		public PbrTubeLightEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

