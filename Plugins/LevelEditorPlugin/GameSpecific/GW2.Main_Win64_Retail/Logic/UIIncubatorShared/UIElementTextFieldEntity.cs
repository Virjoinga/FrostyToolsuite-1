using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIElementTextFieldEntityData")]
	public class UIElementTextFieldEntity : UIElementEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIElementTextField";

		public UIElementTextFieldEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

