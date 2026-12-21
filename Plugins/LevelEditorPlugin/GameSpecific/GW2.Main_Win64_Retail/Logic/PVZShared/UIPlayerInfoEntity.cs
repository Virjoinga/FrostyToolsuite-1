using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIPlayerInfoEntityData")]
	public class UIPlayerInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPlayerInfo";

		public UIPlayerInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

