using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ShaderParameterEntityData")]
	public class ShaderParameterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ShaderParameter";

		public ShaderParameterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

