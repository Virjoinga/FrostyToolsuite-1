using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UICoopPlayerAttributeEntityData")]
	public class UICoopPlayerAttributeEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICoopPlayerAttribute";

		public UICoopPlayerAttributeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

