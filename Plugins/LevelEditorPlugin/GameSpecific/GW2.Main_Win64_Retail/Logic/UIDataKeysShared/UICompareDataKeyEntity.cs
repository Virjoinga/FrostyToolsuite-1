using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UICompareDataKeyEntityData")]
	public class UICompareDataKeyEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICompareDataKey";

		public UICompareDataKeyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

