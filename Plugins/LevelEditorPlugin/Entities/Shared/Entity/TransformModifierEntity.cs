using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "TransformModifierEntityData")]
	public class TransformModifierEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TransformModifier";
		public override dynamic Realm => Data.Realm;

		public TransformModifierEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

