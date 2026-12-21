using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIUserInfoEntityData")]
	public class UIUserInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIUserInfo";

		public UIUserInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

