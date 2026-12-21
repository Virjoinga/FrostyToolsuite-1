using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WaterEntityData")]
	public class WaterEntity : GamePhysicsEntity
	{
		public new dynamic Data => data;

		public WaterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

