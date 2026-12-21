using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIPlayerFrustumWidgetData")]
	public class UIPlayerFrustumWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPlayerFrustumWidget";

		public UIPlayerFrustumWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

