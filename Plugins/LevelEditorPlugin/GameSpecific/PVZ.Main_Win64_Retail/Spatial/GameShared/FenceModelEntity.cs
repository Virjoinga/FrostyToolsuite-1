using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "FenceModelEntityData")]
	public class FenceModelEntity : StaticModelEntity
	{
		public new dynamic Data => data;

		public FenceModelEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

