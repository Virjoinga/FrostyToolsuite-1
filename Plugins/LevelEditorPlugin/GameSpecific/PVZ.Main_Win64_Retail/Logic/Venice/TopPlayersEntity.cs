using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TopPlayersEntityData")]
	public class TopPlayersEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TopPlayers";

		public TopPlayersEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

