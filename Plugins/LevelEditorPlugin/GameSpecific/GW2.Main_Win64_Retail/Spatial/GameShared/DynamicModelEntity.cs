using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DynamicModelEntityData")]
	public class DynamicModelEntity : DynamicGamePhysicsEntity
	{
		public new dynamic Data => data;

		public DynamicModelEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

