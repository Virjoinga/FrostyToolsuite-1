using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "FloatPhysicsActionData")]
	public class FloatPhysicsAction : PhysicsAction
	{
		public new dynamic Data => data;
		public override string DisplayName => "FloatPhysicsAction";

		public FloatPhysicsAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

