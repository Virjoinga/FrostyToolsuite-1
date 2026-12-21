using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PullPhysicsObjectEntityData")]
	public class PullPhysicsObjectEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PullPhysicsObject";

		public PullPhysicsObjectEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

