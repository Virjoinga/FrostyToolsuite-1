using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TerrainShaderParameterEntityData")]
	public class TerrainShaderParameterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TerrainShaderParameter";

		public TerrainShaderParameterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

