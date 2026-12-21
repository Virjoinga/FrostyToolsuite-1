using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIElementButtonEntityData")]
	public class UIElementButtonEntity : UIElementEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIElementButton";

		public UIElementButtonEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

