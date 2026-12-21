using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VoiceOverConversationEntityData")]
	public class VoiceOverConversationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "VoiceOverConversation";

		public VoiceOverConversationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

