using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "MessageEntityData")]
	public class MessageEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Message";

		public MessageEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

