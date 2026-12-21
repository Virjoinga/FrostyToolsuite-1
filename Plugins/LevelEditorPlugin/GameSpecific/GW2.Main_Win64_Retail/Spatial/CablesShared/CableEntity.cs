using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CableEntityData")]
	public class CableEntity : StaticModelEntity
	{
		public new dynamic Data => data;

		public CableEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

