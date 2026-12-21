using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "OnlinePlaylistEntityData")]
	public class OnlinePlaylistEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "OnlinePlaylist";

		public OnlinePlaylistEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

