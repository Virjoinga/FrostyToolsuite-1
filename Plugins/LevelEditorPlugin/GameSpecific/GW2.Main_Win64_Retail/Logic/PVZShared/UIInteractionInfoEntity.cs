using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIInteractionInfoEntityData")]
	public class UIInteractionInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIInteractionInfo";

		public UIInteractionInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

