using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIGraphEntityData")]
	public class UIGraphEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIGraph";

		public UIGraphEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

