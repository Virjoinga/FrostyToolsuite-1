using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIElementFillEntityData")]
	public class UIElementFillEntity : UIElementEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIElementFill";

		public UIElementFillEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

