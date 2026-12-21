using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ProximityBulletEntityData")]
	public class ProximityBulletEntity : BulletEntity
	{
		public new dynamic Data => data;

		public ProximityBulletEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

