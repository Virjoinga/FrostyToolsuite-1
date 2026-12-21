using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RadiosityModifierEntityData")]
	public class RadiosityModifierEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public RadiosityModifierEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

