using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "FollowObjectEntityData")]
	public class FollowObjectEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "FollowObject";

		public FollowObjectEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

