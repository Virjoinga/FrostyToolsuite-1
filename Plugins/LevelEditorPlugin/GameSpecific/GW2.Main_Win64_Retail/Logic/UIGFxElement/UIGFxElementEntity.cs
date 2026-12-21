using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIGFxElementEntityData")]
	public class UIGFxElementEntity : UIElementEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIGFxElement";

		public UIGFxElementEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

