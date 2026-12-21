using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "OBBCollisionEntityData")]
	public class OBBCollisionEntity : GameComponentEntity
	{
		public new dynamic Data => data;

		public OBBCollisionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

