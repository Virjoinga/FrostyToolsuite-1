using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "WindPhysicsActionData")]
	public class WindPhysicsAction : PhysicsAction
	{
		public new dynamic Data => data;
		public override string DisplayName => "WindPhysicsAction";

		public WindPhysicsAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

