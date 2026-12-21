using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ControllableEntityData")]
	public class ControllableEntity : GamePhysicsEntity
	{
		public new dynamic Data => data;

		public ControllableEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

