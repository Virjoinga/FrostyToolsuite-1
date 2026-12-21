using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIElementVideoEntityData")]
	public class UIElementVideoEntity : UIElementEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIElementVideo";

		public UIElementVideoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

