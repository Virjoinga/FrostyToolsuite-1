using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SkeletonInputEntityData")]
	public class SkeletonInputEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SkeletonInput";

		public SkeletonInputEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

