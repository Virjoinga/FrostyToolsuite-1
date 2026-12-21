using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ConditionalTransformEntityData")]
	public class ConditionalTransformEntity : ConditionalStateEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ConditionalTransform";
		public override dynamic Realm => Data.Realm;

		public ConditionalTransformEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

