using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "EulerTransformEntityData")]
	public class EulerTransformEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EulerTransform";
		public override dynamic Realm => Data.Realm;

		public EulerTransformEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

