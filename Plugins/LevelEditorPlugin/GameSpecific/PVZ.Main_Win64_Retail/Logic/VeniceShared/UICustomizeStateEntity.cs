using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICustomizeStateEntityData")]
	public class UICustomizeStateEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICustomizeState";
		public override dynamic Realm => Data.Realm;

		public UICustomizeStateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

