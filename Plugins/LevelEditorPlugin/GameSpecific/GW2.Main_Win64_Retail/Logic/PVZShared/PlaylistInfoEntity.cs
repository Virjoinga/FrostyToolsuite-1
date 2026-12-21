using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PlaylistInfoEntityData")]
	public class PlaylistInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlaylistInfo";

		public PlaylistInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

