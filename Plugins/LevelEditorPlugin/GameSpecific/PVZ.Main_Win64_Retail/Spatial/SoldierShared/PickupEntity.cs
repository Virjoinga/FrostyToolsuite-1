using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PickupEntityData")]
	public class PickupEntity : GamePhysicsEntity
	{
		public new dynamic Data => data;

		public PickupEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

