using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UINPXTooltipEntityData")]
	public class UINPXTooltipEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UINPXTooltip";
		public override dynamic Realm => Data.Realm;

		public UINPXTooltipEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

