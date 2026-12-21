using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ClientUIBadConnectionEntityData")]
	public class ClientUIBadConnectionEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClientUIBadConnection";

		public ClientUIBadConnectionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

