using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIObjectTagEntityData")]
	public class UIObjectTagEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public UIObjectTagEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

