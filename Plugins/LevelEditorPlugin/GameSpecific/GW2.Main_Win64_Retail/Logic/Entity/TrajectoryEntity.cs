using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TrajectoryEntityData")]
	public class TrajectoryEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Trajectory";

		public TrajectoryEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

