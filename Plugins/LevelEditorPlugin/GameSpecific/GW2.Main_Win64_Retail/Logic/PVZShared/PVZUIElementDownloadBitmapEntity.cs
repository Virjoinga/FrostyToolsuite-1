using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUIElementDownloadBitmapEntityData")]
	public class PVZUIElementDownloadBitmapEntity : UIElementBitmapEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUIElementDownloadBitmap";

		public PVZUIElementDownloadBitmapEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

