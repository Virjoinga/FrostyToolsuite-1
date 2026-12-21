using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BangerEntityData")]
	public class BangerEntity : DynamicGamePhysicsEntity
	{
		public new dynamic Data => data;

		public BangerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

