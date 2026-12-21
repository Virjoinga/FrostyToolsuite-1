using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UILocalizeTimeEntityData")]
	public class UILocalizeTimeEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UILocalizeTime";
		public override dynamic Realm => Data.Realm;

		public UILocalizeTimeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

