using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "IndirectCubeMapData")]
	public class IndirectCubeMap : SpatialEntity
	{
		public new dynamic Data => data;

		public IndirectCubeMap(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

