using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BFUIElementColorizedBitmapEntityData")]
	public class BFUIElementColorizedBitmapEntity : UIElementBitmapEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BFUIElementColorizedBitmap";

		public BFUIElementColorizedBitmapEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

