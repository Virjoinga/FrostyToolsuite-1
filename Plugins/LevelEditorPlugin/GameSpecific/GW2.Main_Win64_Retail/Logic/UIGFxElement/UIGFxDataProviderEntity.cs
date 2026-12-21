using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIGFxDataProviderEntityData")]
	public class UIGFxDataProviderEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIGFxDataProvider";

		public UIGFxDataProviderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

