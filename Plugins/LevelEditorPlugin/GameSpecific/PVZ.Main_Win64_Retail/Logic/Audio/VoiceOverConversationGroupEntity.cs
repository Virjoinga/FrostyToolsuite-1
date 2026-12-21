using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VoiceOverConversationGroupEntityData")]
	public class VoiceOverConversationGroupEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "VoiceOverConversationGroup";

		public VoiceOverConversationGroupEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

