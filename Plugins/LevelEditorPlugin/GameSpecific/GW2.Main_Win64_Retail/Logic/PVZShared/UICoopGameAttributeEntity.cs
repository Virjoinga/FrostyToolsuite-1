using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UICoopGameAttributeEntityData")]
	public class UICoopGameAttributeEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICoopGameAttribute";

		public UICoopGameAttributeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

