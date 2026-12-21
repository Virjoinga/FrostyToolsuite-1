using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIElementCustomEntityData")]
	public class UIElementCustomEntity : UIElementEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIElementCustom";

		public UIElementCustomEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

