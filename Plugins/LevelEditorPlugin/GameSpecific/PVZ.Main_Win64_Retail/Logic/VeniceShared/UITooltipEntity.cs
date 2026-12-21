using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UITooltipEntityData")]
	public class UITooltipEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UITooltip";
		public override dynamic Realm => Data.Realm;

		public UITooltipEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

