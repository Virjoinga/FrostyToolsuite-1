using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUIElementDynamicBitmapEntityData")]
	public class PVZUIElementDynamicBitmapEntity : UIElementBitmapEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUIElementDynamicBitmap";

		public PVZUIElementDynamicBitmapEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

