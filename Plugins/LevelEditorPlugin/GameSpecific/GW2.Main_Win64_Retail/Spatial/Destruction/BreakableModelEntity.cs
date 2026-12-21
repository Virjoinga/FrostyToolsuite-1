using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BreakableModelEntityData")]
	public class BreakableModelEntity : GamePhysicsEntity
	{
		public new dynamic Data => data;

		public BreakableModelEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

