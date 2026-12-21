using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LadderEntityData")]
	public class LadderEntity : StaticModelEntity
	{
		public new dynamic Data => data;

		public LadderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

