using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIConnectionEntityData")]
	public class UIConnectionEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIConnection";
		public override dynamic Realm => Data.Realm;

		public UIConnectionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

