using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIOnlineEntityData")]
	public class UIOnlineEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIOnline";
		public override dynamic Realm => Data.Realm;

		public UIOnlineEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

