using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VoiceOverEventEntityData")]
	public class VoiceOverEventEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "VoiceOverEvent";

		public VoiceOverEventEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

