using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "OnlinePlaylistControlEntityData")]
	public class OnlinePlaylistControlEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "OnlinePlaylistControl";

		public OnlinePlaylistControlEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

