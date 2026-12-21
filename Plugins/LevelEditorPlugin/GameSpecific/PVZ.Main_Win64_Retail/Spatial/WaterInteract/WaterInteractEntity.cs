using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WaterInteractEntityData")]
	public class WaterInteractEntity : GamePhysicsEntity
	{
		public new dynamic Data => data;

		public WaterInteractEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

