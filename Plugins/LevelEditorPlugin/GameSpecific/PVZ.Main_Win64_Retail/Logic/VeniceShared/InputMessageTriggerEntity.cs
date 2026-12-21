using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "InputMessageTriggerEntityData")]
	public class InputMessageTriggerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "InputMessageTrigger";
		public override dynamic Realm => Data.Realm;

		public InputMessageTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

