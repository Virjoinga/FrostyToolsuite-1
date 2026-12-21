using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UITestDataProviderEntityData")]
	public class UITestDataProviderEntity : UIGFxDataProviderEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UITestDataProvider";

		public UITestDataProviderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

