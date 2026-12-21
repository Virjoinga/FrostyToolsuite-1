using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZCommanderEntityData")]
	public class PVZCommanderEntity : GameComponentEntity
	{
		public new dynamic Data => data;

		public PVZCommanderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

