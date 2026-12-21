using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "SpriteDofParamConverterEntityData")]
	public class SpriteDofParamConverterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SpriteDofParamConverter";

		public SpriteDofParamConverterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

