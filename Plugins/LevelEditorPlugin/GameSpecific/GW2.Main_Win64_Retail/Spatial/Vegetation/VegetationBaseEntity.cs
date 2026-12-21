using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "VegetationBaseEntityData")]
	public class VegetationBaseEntity : GameComponentEntity
	{
		public new dynamic Data => data;

		public VegetationBaseEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

