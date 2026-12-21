using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUIElementBitmapEntityData")]
	public class PVZUIElementBitmapEntity : UIElementBitmapEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUIElementBitmap";

		public PVZUIElementBitmapEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

