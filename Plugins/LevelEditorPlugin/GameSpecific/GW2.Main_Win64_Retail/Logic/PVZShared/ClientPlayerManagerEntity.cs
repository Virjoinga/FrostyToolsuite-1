using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ClientPlayerManagerEntityData")]
	public class ClientPlayerManagerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClientPlayerManager";

		public ClientPlayerManagerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

