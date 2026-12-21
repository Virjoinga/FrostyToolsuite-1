using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIProgressionInfoEntityData")]
	public class UIProgressionInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIProgressionInfo";

		public UIProgressionInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

