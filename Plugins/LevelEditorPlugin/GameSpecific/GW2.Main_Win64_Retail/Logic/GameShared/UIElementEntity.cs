using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIElementEntityData")]
	public class UIElementEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIElement";

		public UIElementEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

