using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ClientCatsVDinosEntityData")]
	public class ClientCatsVDinosEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClientCatsVDinos";

		public ClientCatsVDinosEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

