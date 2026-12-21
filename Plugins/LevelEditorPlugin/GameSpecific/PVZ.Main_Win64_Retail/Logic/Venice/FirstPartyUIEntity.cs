using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "FirstPartyUIEntityData")]
	public class FirstPartyUIEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "FirstPartyUI";

		public FirstPartyUIEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

