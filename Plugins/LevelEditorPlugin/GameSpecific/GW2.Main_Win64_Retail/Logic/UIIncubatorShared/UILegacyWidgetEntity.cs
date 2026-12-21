using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UILegacyWidgetEntityData")]
	public class UILegacyWidgetEntity : UIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UILegacyWidget";

		public UILegacyWidgetEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

