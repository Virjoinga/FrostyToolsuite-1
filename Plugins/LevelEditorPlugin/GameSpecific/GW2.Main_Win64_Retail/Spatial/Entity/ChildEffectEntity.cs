using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ChildEffectEntityData")]
	public class ChildEffectEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public ChildEffectEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

