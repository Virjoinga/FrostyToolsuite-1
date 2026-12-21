using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ClientHumanPlayerEntityData")]
	public class ClientHumanPlayerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClientHumanPlayer";

		public ClientHumanPlayerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

