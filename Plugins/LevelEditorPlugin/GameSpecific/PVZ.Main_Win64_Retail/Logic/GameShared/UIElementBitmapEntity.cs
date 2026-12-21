using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIElementBitmapEntityData")]
	public class UIElementBitmapEntity : UIElementEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIElementBitmap";

		public UIElementBitmapEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

