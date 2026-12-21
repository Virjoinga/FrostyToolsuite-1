using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIElementEditBoxEntityData")]
	public class UIElementEditBoxEntity : UIElementEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIElementEditBox";

		public UIElementEditBoxEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

