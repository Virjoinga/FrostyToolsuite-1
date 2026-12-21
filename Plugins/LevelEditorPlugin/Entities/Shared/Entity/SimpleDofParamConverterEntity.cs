using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "SimpleDofParamConverterEntityData")]
	public class SimpleDofParamConverterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SimpleDofParamConverter";

		public SimpleDofParamConverterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

