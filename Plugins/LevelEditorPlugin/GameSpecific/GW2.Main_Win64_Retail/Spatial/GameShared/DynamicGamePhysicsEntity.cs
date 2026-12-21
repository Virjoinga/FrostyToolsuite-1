using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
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

