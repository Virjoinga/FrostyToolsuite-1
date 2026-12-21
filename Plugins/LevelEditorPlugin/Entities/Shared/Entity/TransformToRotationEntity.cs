using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "TransformToRotationEntityData")]
	public class TransformToRotationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TransformToRotation";
		public override dynamic Realm => Data.Realm;

		public TransformToRotationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

