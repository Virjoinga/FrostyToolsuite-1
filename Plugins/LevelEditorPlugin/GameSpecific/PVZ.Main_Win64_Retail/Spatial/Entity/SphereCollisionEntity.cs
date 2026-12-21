using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SphereCollisionEntityData")]
	public class SphereCollisionEntity : GameComponentEntity
	{
		public new dynamic Data => data;

		public SphereCollisionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

