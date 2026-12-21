using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIObjectTagInfoEntityData")]
	public class UIObjectTagInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIObjectTagInfo";

		public UIObjectTagInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

