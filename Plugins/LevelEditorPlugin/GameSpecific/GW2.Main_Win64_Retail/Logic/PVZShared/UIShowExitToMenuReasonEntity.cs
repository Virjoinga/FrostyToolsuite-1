using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIShowExitToMenuReasonEntityData")]
	public class UIShowExitToMenuReasonEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIShowExitToMenuReason";
		public override dynamic Realm => Data.Realm;

		public UIShowExitToMenuReasonEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

