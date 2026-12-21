using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AnimatedTransformEntityData")]
	public class AnimatedTransformEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AnimatedTransform";

		public AnimatedTransformEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

