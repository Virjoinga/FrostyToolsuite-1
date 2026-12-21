using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIQuestInfoEntityData")]
	public class UIQuestInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIQuestInfo";

		public UIQuestInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

