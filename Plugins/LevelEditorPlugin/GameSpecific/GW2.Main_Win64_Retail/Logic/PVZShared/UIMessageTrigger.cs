using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIMessageTriggerData")]
	public class UIMessageTrigger : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIMessageTrigger";
		public override dynamic Realm => Data.Realm;

		public UIMessageTrigger(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

