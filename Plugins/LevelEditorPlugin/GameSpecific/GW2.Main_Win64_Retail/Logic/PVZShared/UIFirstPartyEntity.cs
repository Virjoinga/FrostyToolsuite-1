using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIFirstPartyEntityData")]
	public class UIFirstPartyEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIFirstParty";

		public UIFirstPartyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

