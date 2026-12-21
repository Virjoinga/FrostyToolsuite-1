using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicsActionData")]
	public class PhysicsAction : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicsAction";

		public PhysicsAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

