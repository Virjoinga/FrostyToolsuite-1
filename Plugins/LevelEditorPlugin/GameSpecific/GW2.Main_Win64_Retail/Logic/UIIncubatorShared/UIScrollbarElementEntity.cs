using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIScrollbarElementEntityData")]
	public class UIScrollbarElementEntity : UIElementEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIScrollbarElement";

		public UIScrollbarElementEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

