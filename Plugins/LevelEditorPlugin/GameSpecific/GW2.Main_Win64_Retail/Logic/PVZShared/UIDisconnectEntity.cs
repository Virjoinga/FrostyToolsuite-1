using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIDisconnectEntityData")]
	public class UIDisconnectEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIDisconnect";
		public override dynamic Realm => Data.Realm;

		public UIDisconnectEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

