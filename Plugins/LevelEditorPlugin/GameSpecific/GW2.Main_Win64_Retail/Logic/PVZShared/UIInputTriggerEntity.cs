using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIInputTriggerEntityData")]
	public class UIInputTriggerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIInputTrigger";
		public override dynamic Realm => Data.Realm;

		public UIInputTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

