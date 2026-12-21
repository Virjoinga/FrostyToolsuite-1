using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DynamicGamePhysicsEntityData")]
	public class DynamicGamePhysicsEntity : GamePhysicsEntity
	{
		public new dynamic Data => data;

		public DynamicGamePhysicsEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

