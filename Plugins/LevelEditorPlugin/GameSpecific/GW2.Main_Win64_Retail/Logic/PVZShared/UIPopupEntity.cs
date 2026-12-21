using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIPopupEntityData")]
	public class UIPopupEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPopup";
		public override dynamic Realm => Data.Realm;

		public UIPopupEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

