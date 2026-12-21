using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIPlayerSwapEntityData")]
	public class UIPlayerSwapEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPlayerSwap";

		public UIPlayerSwapEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

