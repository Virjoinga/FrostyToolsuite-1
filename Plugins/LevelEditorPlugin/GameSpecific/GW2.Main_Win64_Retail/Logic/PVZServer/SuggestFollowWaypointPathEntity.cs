using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SuggestFollowWaypointPathEntityData")]
	public class SuggestFollowWaypointPathEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SuggestFollowWaypointPath";

		public SuggestFollowWaypointPathEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

