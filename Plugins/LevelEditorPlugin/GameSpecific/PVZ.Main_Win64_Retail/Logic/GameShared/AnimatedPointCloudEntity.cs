using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AnimatedPointCloudEntityData")]
	public class AnimatedPointCloudEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AnimatedPointCloud";
		public override dynamic Realm => Data.Realm;

		public AnimatedPointCloudEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

