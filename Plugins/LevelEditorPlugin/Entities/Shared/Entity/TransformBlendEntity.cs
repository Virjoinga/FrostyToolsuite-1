using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "TransformBlendEntityData")]
	public class TransformBlendEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TransformBlend";
		public override dynamic Realm => Data.Realm;

		public TransformBlendEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

