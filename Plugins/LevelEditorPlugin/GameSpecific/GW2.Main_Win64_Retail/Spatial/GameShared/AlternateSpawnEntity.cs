using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AlternateSpawnEntityData")]
	public class AlternateSpawnEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public AlternateSpawnEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

