using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "RadiosityMaterialEntityData")]
	public class RadiosityMaterialEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "RadiosityMaterial";

		public RadiosityMaterialEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

